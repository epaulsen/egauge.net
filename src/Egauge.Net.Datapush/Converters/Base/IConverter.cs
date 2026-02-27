using Egauge.Net.Datapush.Models;

namespace Egauge.Net.Datapush.Converters;

public interface IConverter
{
    string EgaugeDataTypeName { get; }

    RegisterReadings Convert(RegisterData egaugeData);
}