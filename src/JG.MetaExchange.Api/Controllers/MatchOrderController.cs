using JG.MetaExchange.Core.Interfaces;
using JG.MetaExchange.Shared.Entities;
using Microsoft.AspNetCore.Mvc;

namespace JG.MetaExchange.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MatchOrderController(IOrderMatcher orderMatcher) : ControllerBase
    {

        [HttpPost]
        public IActionResult GetTradesForOrder([FromBody] Order order)
        {
            var trades = orderMatcher.MatchOrder(order);
            return Ok(trades);
        }
    }
}
