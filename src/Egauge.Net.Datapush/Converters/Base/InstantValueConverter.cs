using Egauge.Net.Datapush.Models;
using UnitsNet;

namespace Egauge.Net.Datapush.Converters;

public abstract class InstantValueConverter(Enum outputUnit, Enum egaugeUnit) : ConverterBase
{
    public override RegisterReadings Convert(RegisterData egaugeData)
    {
        List<Reading> readings = new();
        foreach (var reading in egaugeData.Readings.Skip(1)) // Skip totalizer
        {
            // Invert value because egauge delta values are negative
            var egaugeUnitValue = Quantity.From(reading.Value * -1, egaugeUnit);
            var value = egaugeUnitValue.ToUnit(outputUnit);

            readings.Add(new Reading(reading.Timestamp, value));
        }

        var unit = UnitAbbreviationsCache.Default.GetDefaultAbbreviation(outputUnit);
        return new RegisterReadings(CreateName(egaugeData.Name), unit, readings);
    }
}