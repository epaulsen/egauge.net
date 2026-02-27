using UnitsNet.Units;

namespace Egauge.Net.Datapush.Converters;

public class VoltageConverter() : InstantValueConverter(ElectricPotentialUnit.Volt, ElectricPotentialUnit.Millivolt)
{
    public override string EgaugeDataTypeName => "V";
}