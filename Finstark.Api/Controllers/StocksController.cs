using Finstark.Api.Dtos.Stock;
using Finstark.Api.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finstark.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _stockService;
        public StocksController(IStockService stockService)
        {
            _stockService = stockService;
        }
        [HttpPost("create-stock")]
        public IActionResult CreateStock(CreateStockRequestModel model)
        {
            var stock = _stockService.Create(model);
            //return CreatedAtAction(nameof(GetStockById), new { id = stock.Id }, stock);
            return Ok(stock);
        }
        [HttpGet("get-all-stocks")]
        public IActionResult GetAllStocks()
        {
            var stocks = _stockService.GetAll();
            return Ok(stocks);
        }
        [HttpGet("get-stock-by-id/{id}")]
        public IActionResult GetStockById(int id)
        {
            var stock = _stockService.GetById(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock);
        }
        [HttpDelete("delete-stock/{id}")]
        public IActionResult DeleteStock(int id)
        {
            _stockService.Delete(id);
            return NoContent();
        }
        [HttpPatch("update-stock/{id}")]
        public IActionResult UpdateStock([FromQuery]int id, [FromBody]UpdateStockRequstModel model)
        {
            var stock = _stockService.Update(id, model);
            return Ok(stock);
        }

    }
}
