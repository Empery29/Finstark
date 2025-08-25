using Finstark.Api.Dtos.Stock;
using Finstark.Api.Repository.Interfaces;
using Finstark.Api.Service.Interfaces;
using Finstark.Api.Data;

namespace Finstark.Api.Service.Implementations
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _stockRepository;
        public StockService(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }
        public StockDto Create(CreateStockRequestModel model)
        {
            var stock = new Stock
            {
                Symbol = model.Symbol,
                CompanyName = model.CompanyName,
                Price = model.Price,
                Purchase = model.Purchase,
                LastDividend = model.LastDividend,
                Industry = model.Industry,
                MarketCap = model.MarketCap

            };
           var stockModel = _stockRepository.Create(stock);

            return new StockDto
            {
                Id = stockModel.Id,
                Symbol = stockModel.Symbol,
                CompanyName = stockModel.CompanyName,
                Price = stockModel.Price,
                Purchase = stockModel.Purchase
            };
        }

        public void Delete(int id)
        {
            _stockRepository.Delete(id);
        }

        public IEnumerable<StockDto> GetAll()
        {
            var stocks = _stockRepository.GetAll();
            return stocks.Select(stock => new StockDto {
                Id = stock.Id,
                Symbol = stock.Symbol,
                CompanyName = stock.CompanyName,
                Price = stock.Price,
                Purchase = stock.Purchase
            });
        }

        public StockDto GetById(int id)
        {
            var stock = _stockRepository.GetById(id);
            return new StockDto
            {
                Id = stock.Id,
                Symbol = stock.Symbol,
                CompanyName = stock.CompanyName,
                Price = stock.Price,
                Purchase = stock.Purchase
            };
        }

        public StockDto Update(int id, UpdateStockRequstModel model)
        {
            var stockToUpdate = _stockRepository.GetById(id);
            stockToUpdate.Price = model.Price > 0 && model.Price != stockToUpdate.Price ? model.Price : stockToUpdate.Price;
            stockToUpdate.LastDividend = model.LastDividend > 0 && model.LastDividend != stockToUpdate.LastDividend ? model.LastDividend : stockToUpdate.LastDividend;
            stockToUpdate.Purchase = model.Purchase > 0 && model.Purchase != stockToUpdate.Purchase ? model.Purchase : stockToUpdate.Purchase;
            stockToUpdate.MarketCap = model.MarketCap > 0 && model.MarketCap != stockToUpdate.MarketCap ? model.MarketCap : stockToUpdate.MarketCap;
            stockToUpdate.Symbol = !string.IsNullOrEmpty(model.Symbol) && model.Symbol != stockToUpdate.Symbol ? model.Symbol : stockToUpdate.Symbol;

            var updatedStock = _stockRepository.Update(stockToUpdate);
            return new StockDto
            {
                Id = updatedStock.Id,
                Symbol = updatedStock.Symbol,
                CompanyName = updatedStock.CompanyName,
                Price = updatedStock.Price,
                Purchase = updatedStock.Purchase
            };
        }
    }
}
