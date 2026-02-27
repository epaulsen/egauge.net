using Egauge.Net.Datapush.Models;

namespace Egauge.Net.Datapush.Converters;

public abstract class ConverterBase : IConverter
{
    public abstract string EgaugeDataTypeName { get; }
    
    public virtual string CreateName(string egaugeName) => egaugeName;
    
    public abstract RegisterReadings Convert(RegisterData egaugeData);

}