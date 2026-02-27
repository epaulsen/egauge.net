using System.Text.RegularExpressions;
using Egauge.Net.Datapush.Models;

namespace Egauge.Net.Datapush.Extensions;

public static partial class EgaugeDataPushExtensions
{
    /// <summary>
    /// Groups the registers by phase name.  Only applicable for power registers.
    /// Registers needs to have the same name, except for phase suffix (L1, L2 or L#.
    /// Example "XQ01 Main Breaker L1" and "XQ01 Main Breaker L2" will be grouped as "XQ01 Main Breaker".
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static Dictionary<string, List<RegisterData>> GroupRegistersByPhase(this IEnumerable<RegisterData> data)
    {
        return data
            .GroupBy(r => r.PhaseLessName())
            .ToDictionary(r => r.Key, r => r.ToList());
    }


    /// <summary>
    /// Summarize the values in a list of <see cref="RegisterData"/> by index
    /// </summary>
    /// <param name="list">List of <see cref="RegisterData"/>,  Lists must have same length</param>
    /// <param name="index">Index position of list to return sum for.</param>
    /// <returns>The sum of all lists for the index position</returns>
    public static double SumByIndex(this IReadOnlyList<RegisterData> list, int index)
    {
        return list.Sum(x => x.Readings[index].Value);
    }


    public static bool NameEndsWithPhase(this string name)
    {
        return PhaseRegex().IsMatch(name);
    }

    public static string PhaseLessName(this RegisterData data)
    {
        if (data.Type != "P")
        {
            return data.Name;
        }

        return data.Name.PhaseLessName();
    }

    public static string PhaseLessName(this string name)
    {
        return name.NameEndsWithPhase() ? name.Substring(0, name.Length - 2).Trim() : name.Trim();
    }

    public static string PhaseName(this string name)
    {
        if (!name.NameEndsWithPhase())
        {
            throw new InvalidOperationException("Name does not end with phase");
        }

        return name.Substring(name.Length - 2).Trim();
    }

    [GeneratedRegex(@"\sL\d$", RegexOptions.Compiled)]
    private static partial Regex PhaseRegex();
}