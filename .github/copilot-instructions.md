# GitHub Copilot Instructions

## Project Overview
This repository contains .NET libraries for working with eGauge energy meters. It provides model classes, converters, and helpers for parsing and normalizing eGauge data push payloads (JSON) into strongly-typed .NET objects.

## Technology Stack
- **Language**: C#
- **Framework**: .NET 10
- **Key Libraries**: UnitsNet (for unit conversions such as energy, power, voltage, current)
- **Test Framework**: xUnit (inferred from project structure)

## Project Structure
- `src/Egauge.Net.Datapush/` – Core library
  - `Models/` – Data models representing eGauge JSON payloads (registers, ranges, readings)
  - `Converters/` – Unit converters for register types (energy, power, voltage, current, THD)
  - `Extensions/` – Extension methods for processing eGauge data push payloads
  - `DataPushConverter.cs` – Deserializes raw eGauge JSON into model objects
  - `DataPushNormalizer.cs` – Normalizes parsed data into time-series register readings
- `test/Egauge.Net.DataPush.Tests/` – Unit tests for the core library

## Domain Context
- **eGauge meters** are energy monitoring devices that push time-series data via HTTP POST in JSON format.
- The JSON payload contains **registers** (named measurement channels with a type such as `P` for power, `E` for energy, `V` for voltage, `I` for current) and **ranges** (time intervals with rows of cumulative register values).
- Register types map to physical units: `P` = Watts, `E` = Watt-hours, `V` = Volts, `I` = Amperes, `S` = VA, `Q` = VAR, `F` = Hz, `T` = °C, `PF` = power factor, `THD` = total harmonic distortion.
- Timestamps use Unix epoch seconds; delta represents the interval between rows in seconds.

## Coding Conventions
- Use C# nullable reference types (`#nullable enable` / project-level `<Nullable>enable</Nullable>`).
- Use `required` properties on model classes rather than constructor parameters where possible.
- Prefer `record` types for immutable value objects (e.g., `TimeSeriesReading`, `RegisterData`).
- Use `System.Text.Json` for serialization/deserialization; avoid Newtonsoft.Json.
- Use `UnitsNet` for unit conversions; avoid raw numeric constants for unit factors.
- Follow standard .NET naming conventions: PascalCase for types and members, camelCase for local variables.
- Keep converters stateless and implement `JsonConverter<T>` from `System.Text.Json`.
