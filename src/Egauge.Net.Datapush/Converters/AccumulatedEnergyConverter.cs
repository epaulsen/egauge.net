using System.Text;
using Egauge.Net.Datapush.Extensions;
using UnitsNet.Units;

namespace Egauge.Net.Datapush.Converters;

public class AccumulatedEnergyConverter() : TotalizerValueConverter(EnergyUnit.KilowattHour, EnergyUnit.Joule)
{
    public override string EgaugeDataTypeName => "P";

    public override string CreateName(string egaugeName)
    {
        StringBuilder builder = new();
        builder.Append(egaugeName.PhaseLessName());
        builder.Append("_energy");
        if (egaugeName.NameEndsWithPhase())
        {
            builder.Append($" {egaugeName.PhaseName()}");
        }
        return builder.ToString();
        return base.CreateName(egaugeName);
    }
}