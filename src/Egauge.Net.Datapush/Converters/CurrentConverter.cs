using UnitsNet.Units;

namespace Egauge.Net.Datapush.Converters;

public class CurrentConverter() : InstantValueConverter(ElectricCurrentUnit.Ampere, ElectricCurrentUnit.Milliampere)
{
    public override string EgaugeDataTypeName => "I";
}