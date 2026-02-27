using System.Text.Json;
using Egauge.Net.Datapush;
using Egauge.Net.Datapush.Models;

namespace Egauge.Net.DataPush.Tests;

public class ConverterTests
{
    [Fact]
    public void TestAll()
    {
        var datapush = JsonSerializer
            .Deserialize<EgaugeDataPushModel>(File.ReadAllText(Path.Combine("TestData", "egaugeData.json")))
            !.Convert();
        
        Assert.Equal(21, datapush.Count);
    }
    
    [Fact]
    public void TestAll_GroupedbyPhase()
    {
        var datapush = JsonSerializer
            .Deserialize<EgaugeDataPushModel>(File.ReadAllText(Path.Combine("TestData", "egaugeData.json")))
            !.Convert(true);
        
        Assert.Equal(13, datapush.Count);
    }
}


