namespace Finstark.Api.Dtos.Stock
{
    public class UpdateStockRequstModel
    {
        public string Symbol { get; set; }
        public decimal Price { get; set; }
        public decimal Purchase { get; set; }
        public decimal LastDividend { get; set; }
        public long MarketCap { get; set; }
    }
}
