using Egauge.Net.Datapush.Models;
using UnitsNet;

namespace Egauge.Net.Datapush.Converters;

public abstract class TotalizerValueConverter(Enum outputUnit, Enum egaugeUnit) : ConverterBase
{
    public override RegisterReadings Convert(RegisterData egaugeData)
    {
        double totalizer = 0;
        List<Reading> readings = new();
        foreach (var reading in egaugeData.Readings)
        {
            totalizer += reading.Value;
            var egaugeValue = Quantity.From(totalizer, egaugeUnit);
            readings.Add(new Reading(reading.Timestamp, egaugeValue.ToUnit(outputUnit)));
        }

        var unit = UnitAbbreviationsCache.Default.GetDefaultAbbreviation(outputUnit);
        return new RegisterReadings(CreateName(egaugeData.Name), unit, readings);
    }
}