using Finstark.Api.Data;
using Finstark.Api.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Finstark.Api.Repository.Implementations
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _db;
        public CommentRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public Comment Create(Comment model)
        {
            var comment = _db.Comments.Add(model);
            _db.SaveChanges();
            return comment.Entity;

        }

        public void Delete(int id)
        {
            _db.Comments.Remove(GetById(id));
            _db.SaveChanges();

        }

        public IEnumerable<Comment> GetAll()
        {
            return _db.Comments.ToList();
        }

        public Comment GetById(int id)
        {
            var comment = _db.Comments.FirstOrDefault(t => t.Id == id);
            if (comment == null)
            {
                throw new Exception("No Comment");
            }
            return comment;
        }

        public Comment Update(Comment model)
        {
            var comment = _db.Comments.Update(model);
            _db.SaveChanges();
            return comment.Entity;
        }
    }
}
