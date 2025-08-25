using Finstark.Api.Data;

namespace Finstark.Api.Repository.Interfaces
{
    public interface ICommentRepository
    {
        Comment Create(Comment model);
        Comment GetById(int id);
        IEnumerable<Comment> GetAll();
        Comment Update(Comment model);
        void Delete(int id);



    }
}
