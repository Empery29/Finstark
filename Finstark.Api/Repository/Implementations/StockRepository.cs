using Finstark.Api.Data;
using Finstark.Api.Repository.Interfaces;

namespace Finstark.Api.Repository.Implementations
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;

        public StockRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public Stock Create(Stock model)
        {
            var stock = _context.Stocks.Add(model);
            _context.SaveChanges();
            return stock.Entity;
        }

        public void Delete(int id)
        {
            _context.Stocks.Remove(GetById(id));
            _context.SaveChanges();
        }

        public IEnumerable<Stock> GetAll()
        {
            return _context.Stocks.ToList();
        }

        public Stock GetById(int id)
        {
           var stock = _context.Stocks.FirstOrDefault(x => x.Id == id);
            if (stock == null)
            {
                throw new Exception("Stock not found");
            }
            return stock;
        }

        public Stock Update(Stock model)
        {
            var stock = _context.Stocks.Update(model);
            _context.SaveChanges();
            return stock.Entity;
        }
    }
}
