using System.Reflection;
using Alborsa.MarketData;
using Xunit;

namespace Alborsa.ArchitectureTests;

public sealed class ModuleBoundariesTests
{
    [Fact]
    public void MarketData_Contains_Instrument_Model()
    {
        Assert.NotNull(typeof(Instrument).GetProperty(nameof(Instrument.Symbol)));
        Assert.NotNull(typeof(Instrument).GetProperty(nameof(Instrument.LastPrice)));
    }

    [Fact]
    public void Modules_Do_Not_Reference_Api()
    {
        var moduleAssemblies = new[]
        {
            typeof(Instrument).Assembly,
            typeof(Alborsa.Identity.CurrentUser).Assembly,
            typeof(Alborsa.Portfolios.Holding).Assembly,
            typeof(Alborsa.Alerts.PriceAlert).Assembly,
            typeof(Alborsa.News.NewsArticle).Assembly,
            typeof(Alborsa.Admin.AuditEvent).Assembly,
        };

        foreach (var assembly in moduleAssemblies)
            Assert.DoesNotContain(assembly.GetReferencedAssemblies(), x => x.Name == "Alborsa.Api");
    }
}
