using UnitsNet.Units;

namespace Egauge.Net.Datapush.Converters;

public class TotalHarmonicDistortionConverter() : InstantValueConverter(RatioUnit.Percent, RatioUnit.PartPerMillion)
{
    public override string EgaugeDataTypeName => "THD";
}