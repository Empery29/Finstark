using Finstark.Api.Data;

namespace Finstark.Api.Repository.Interfaces
{
    public interface IStockRepository
    {
        Stock Create(Stock model);
        Stock GetById(int id);
        IEnumerable<Stock> GetAll();
        Stock Update(Stock model);
        void Delete(int id);
    }
}
