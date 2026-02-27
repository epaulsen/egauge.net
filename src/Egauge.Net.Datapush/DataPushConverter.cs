using Egauge.Net.Datapush.Converters;
using Egauge.Net.Datapush.Extensions;
using Egauge.Net.Datapush.Models;
using UnitsNet;

namespace Egauge.Net.Datapush;

public static class DataPushConverter
{
    private static List<IConverter> _converters = new()
    {
        new VoltageConverter(),
        new CurrentConverter(),
        new ElectricalPowerConverter(),
        new AccumulatedEnergyConverter(),
        new TotalHarmonicDistortionConverter()
    };

    /// <summary>
    /// Converts the Egauge data push model to a dictionary of register readings
    /// Readings are converted from egauge format to the base unit of measurement for each register.
    /// </summary>
    /// <param name="model"></param>
    /// <param name="groupByPhase"></param>
    /// <returns></returns>
    public static Dictionary<string, RegisterReadings> Convert(this EgaugeDataPushModel model,
        bool groupByPhase = false)
    {
        List<RegisterReadings> result = new();
        var normalized = model.Normalize();
        foreach (var registerData in normalized)
        {
            foreach (var converter in _converters)
            {
                if (converter.EgaugeDataTypeName == registerData.Value.Type)
                {
                    var converted = converter.Convert(registerData.Value);
                    result.Add(converted);
                }
            }
        }

        if (groupByPhase)
        {
            // This has many assumptions and may not work, depending on your egauge setup:
            // 1: The register names must be in the format "RegisterName-Phase", where phase is a single character (e.g. L1, L2, L3)
            // 2: All registers in the group must have the same unit of measurement and the same number of readings
            result = result.GroupBy(r => r.Name.PhaseLessName())
                .Select(g => new RegisterReadings(g.Key, g.First().UnitOfMeasurement, g.SumByIndex()))
                .ToList();
        }

        return result.GroupBy(x => x.Name).ToDictionary(x => x.Key, x => x.Single());
    }
}

internal static class SumExtensions
{
    public static IList<Reading> SumByIndex(this IEnumerable<RegisterReadings> grouped)
    {
        var asList = grouped.ToList();
        List<Reading> result = new();

        var type = grouped.First().Readings.First().Value.Unit;

        for (int i = 0; i < asList[0].Readings.Count; i++)
        {
            var timestamp = asList[0].Readings[i].Timestamp;
            double value = asList.Select(x => x.Readings[i].Value).Sum(x => (double)x.Value);
            result.Add(new Reading(timestamp, Quantity.From(value, type)));
        }
        
        return result;
    }
}