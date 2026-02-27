using UnitsNet;

namespace Egauge.Net.Datapush.Models;

public record RegisterReadings(string Name,string UnitOfMeasurement, IList<Reading> Readings);

public record Reading(DateTimeOffset Timestamp, IQuantity Value);