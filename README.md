# egauge.net

A .NET library for parsing and converting data received from [eGauge](https://www.egauge.net/) energy monitoring devices via their data push feature.

## Overview

eGauge devices can be configured to push measurement data to an external endpoint at regular intervals. This library provides:

- Strongly typed models for deserializing the eGauge JSON data push payload
- Normalization of the raw time-series data into per-register readings
- Unit conversion from eGauge's internal units to standard SI units (using [UnitsNet](https://github.com/angularsen/UnitsNet))
- Optional aggregation of multi-phase power readings into a single value

## Requirements

- .NET 10.0 or later

## Installation

Reference the `Egauge.Net.Datapush` project in your solution:

```xml
<ProjectReference Include="path/to/src/Egauge.Net.Datapush/Egauge.Net.Datapush.csproj" />
```

## eGauge Data Push Format

eGauge devices push data as a JSON payload containing two top-level arrays:

- **`registers`** – metadata for each measured channel (name, type, and device ID)
- **`ranges`** – one or more time ranges, each containing a Unix timestamp (`ts`), an interval in seconds (`delta`), and a 2-D array of `rows` where each row holds one sample per register

```json
{
  "registers": [
    { "name": "L1 Voltage", "type": "V", "did": 0 },
    { "name": "S1 Amperage", "type": "I", "did": 1 }
  ],
  "ranges": [
    {
      "ts": 1706612832,
      "delta": 1.0,
      "rows": [
        [806442404585, 2254849684],
        [-230637, -848]
      ]
    }
  ]
}
```

> **Note:** The first row of each range contains cumulative totalizer values. Subsequent rows contain delta values (negative, because the device counts downward). The library handles this automatically.

## Getting Started

### 1. Deserialize the payload

Use `System.Text.Json` to deserialize the raw JSON string into an `EgaugeDataPushModel`:

```csharp
using System.Text.Json;
using Egauge.Net.Datapush;
using Egauge.Net.Datapush.Models;

string json = File.ReadAllText("egaugeData.json"); // or read from your HTTP endpoint
var model = JsonSerializer.Deserialize<EgaugeDataPushModel>(json)!;
```

### 2. Convert to standard readings

Call the `Convert()` extension method to get a dictionary of register readings, keyed by register name. Values are automatically converted to their standard SI units:

```csharp
Dictionary<string, RegisterReadings> readings = model.Convert();

foreach (var (name, register) in readings)
{
    Console.WriteLine($"{name} [{register.UnitOfMeasurement}]");
    foreach (var reading in register.Readings)
    {
        Console.WriteLine($"  {reading.Timestamp:O}  {reading.Value}");
    }
}
```

### 3. Group multi-phase registers (optional)

If your eGauge is configured with per-phase power registers following the naming convention `"RegisterName L1"`, `"RegisterName L2"`, `"RegisterName L3"`, pass `groupByPhase: true` to sum the phases into a single register:

```csharp
Dictionary<string, RegisterReadings> readings = model.Convert(groupByPhase: true);
```

For example, registers named `"Main Breaker L1"`, `"Main Breaker L2"`, and `"Main Breaker L3"` will be combined into a single entry called `"Main Breaker_power"`.

## Supported Register Types

| eGauge type | Description | Output unit | Output name suffix |
|-------------|-------------|-------------|-------------------|
| `V` | Voltage | Volt (V) | *(none)* |
| `I` | Current | Ampere (A) | *(none)* |
| `P` | Active power | Watt (W) | `_power` |
| `P` | Accumulated energy (totalizer) | Kilowatt-hour (kWh) | `_energy` |
| `THD` | Total Harmonic Distortion | Percent (%) | *(none)* |

> For every register with type `P`, the library produces **two** output entries: one for instantaneous active power (suffix `_power`, e.g. `"Main Breaker_power"`) and one for accumulated energy (suffix `_energy`, e.g. `"Main Breaker_energy"`).

> Registers with other type codes (e.g. `S`) are silently ignored by the converter.

## Data Models

### `EgaugeDataPushModel`
The top-level deserialized model.

| Property | Type | Description |
|----------|------|-------------|
| `Registers` | `List<EgaugeDataRegister>` | Metadata for each register |
| `Ranges` | `List<EgaugeDataRange>` | Time ranges with sample data |

### `RegisterReadings`
The output produced by `Convert()` for each register.

| Property | Type | Description |
|----------|------|-------------|
| `Name` | `string` | Register name |
| `UnitOfMeasurement` | `string` | Abbreviated unit (e.g. `"V"`, `"A"`, `"W"`) |
| `Readings` | `IList<Reading>` | Time-stamped measurement values |

### `Reading`
A single measurement.

| Property | Type | Description |
|----------|------|-------------|
| `Timestamp` | `DateTimeOffset` | UTC time of the reading |
| `Value` | `IQuantity` | Measurement value (UnitsNet quantity) |

