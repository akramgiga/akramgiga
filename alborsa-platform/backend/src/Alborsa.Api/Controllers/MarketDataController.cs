using Alborsa.Api.Infrastructure;
using Alborsa.MarketData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alborsa.Api.Controllers;

[ApiController]
[Route("api/v1/market")]
public sealed class MarketDataController(AlborsaDbContext db) : ControllerBase
{
    [HttpGet("prices")]
    [ResponseCache(Duration = 15, Location = ResponseCacheLocation.Any, NoStore = false)]
    public async Task<ActionResult<IReadOnlyCollection<PriceSnapshot>>> GetPrices(CancellationToken cancellationToken)
    {
        var prices = await db.Instruments
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Symbol)
            .Select(x => new PriceSnapshot(x.Symbol, x.NameAr, x.Category, x.Unit, x.LastPrice, x.ChangePercent, x.PriceUpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(prices);
    }

    [HttpGet("prices/{symbol}")]
    public async Task<ActionResult<PriceSnapshot>> GetPrice(string symbol, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(symbol) || symbol.Length > 32)
            return BadRequest(new { error = "invalid_symbol" });

        var price = await db.Instruments
            .AsNoTracking()
            .Where(x => x.IsActive && x.Symbol == symbol.Trim().ToUpperInvariant())
            .Select(x => new PriceSnapshot(x.Symbol, x.NameAr, x.Category, x.Unit, x.LastPrice, x.ChangePercent, x.PriceUpdatedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);

        return price is null ? NotFound(new { error = "instrument_not_found" }) : Ok(price);
    }
}
