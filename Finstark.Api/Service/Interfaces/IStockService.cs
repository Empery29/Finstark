using Finstark.Api.Dtos.Stock;

namespace Finstark.Api.Service.Interfaces
{
    public interface IStockService
    {
        StockDto Create(CreateStockRequestModel model);
        StockDto GetById(int id);
        IEnumerable<StockDto> GetAll();
        StockDto Update(int id, UpdateStockRequstModel model);
        void Delete(int id);


    }
}
