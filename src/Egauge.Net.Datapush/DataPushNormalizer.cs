using Egauge.Net.Datapush.Extensions;
using Egauge.Net.Datapush.Models;
using UnitsNet;
using UnitsNet.Units;

namespace Egauge.Net.Datapush;

public static class DataPushNormalizer
{
    /// <summary>
    /// Normalize the data push model to a list of register data
    /// The register data contains the register type, name and a list of register readings
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    public static Dictionary<string, RegisterData> Normalize(this EgaugeDataPushModel model)
    {
        Dictionary<string, RegisterData> normalized = new();

        foreach (var egaugeDataRange in model.Ranges)
        {
            for (int i = 0; i < model.Registers.Count; i++)
            {
                if (!normalized.TryGetValue(model.Registers[i].Name, out var registerData))
                {
                    registerData = new RegisterData(Type: model.Registers[i].Type,
                        Name: model.Registers[i].Name,
                        DataId: model.Registers[i].Did,
                        Readings: egaugeDataRange.ReadRangeValues(i).ToList());
                    normalized.Add(model.Registers[i].Name, registerData);
                    continue;
                }
                
                registerData.Readings.AddRange(egaugeDataRange.ReadRangeValues(i));
            }
        }

        return normalized;
    }

    private static IEnumerable<TimeSeriesReading> ReadRangeValues(this EgaugeDataRange range, int registerIndex)
    {
        decimal startTs = Convert.ToDecimal(range.Ts * 1000);

        for (int i = 0; i < range.Rows.Count; i++)
        {
            var row = range.Rows[i];
            var timeStamp =
                DateTimeOffset.FromUnixTimeMilliseconds(
                    Convert.ToInt64(startTs - Convert.ToDecimal(range.Delta * i * 1000)));
            yield return new TimeSeriesReading(timeStamp, row[registerIndex]);
        }
    }
}

public record TimeSeriesReading(DateTimeOffset Timestamp, double Value);

public record RegisterData(
    string Type,
    string Name,
    int DataId,
    List<TimeSeriesReading> Readings);