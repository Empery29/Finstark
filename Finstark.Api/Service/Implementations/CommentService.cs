using Finshark.Api.Service.Interfaces;
using Finstark.Api.Data;
using Finstark.Api.Dtos.Comment;
using Finstark.Api.Repository.Interfaces;
using Finstark.Api.Service.Interfaces;

namespace Finshark.Api.Service.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }
        public CommentDto Create(CreateCommentRequestModel model)
        {
            var comment = new Comment
            {
                Tittle = model.Tittle,
                Content = model.Content,
                CreatedAt = model.CreatedAt

            };
            var commentModel = _commentRepository.Create(comment);
            return new CommentDto
            {
                Id = commentModel.Id,
                Tittle = commentModel.Tittle,
                Content = commentModel.Content,
                CreatedAt = commentModel.CreatedAt
            };
        }

        public CommentDto GetById(int id)
        {
            var comment = _commentRepository.GetById(id);
            return new CommentDto
            {
                Id = comment.Id,
                Tittle = comment.Tittle,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            };
        }

        public IEnumerable<CommentDto> GetAll()
        {
            var comments = _commentRepository.GetAll();
            return comments.Select(comment => new CommentDto
            {
                Id = comment.Id,
                Tittle = comment.Tittle,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            });
        }

        public CommentDto Update(int id, UpdateCommentRequestModel model)
        {
            var commentToUpdate = _commentRepository.GetById(id);
            commentToUpdate.Tittle = !string.IsNullOrEmpty(model.Tittle) && model.Tittle != commentToUpdate.Tittle ? model.Tittle : commentToUpdate.Tittle;
            commentToUpdate.Content = !string.IsNullOrEmpty(model.Content) && model.Content != commentToUpdate.Content ? model.Content : commentToUpdate.Content;
            commentToUpdate.CreatedAt = model.CreatedAt != default(DateTime) && model.CreatedAt != commentToUpdate.CreatedAt ? model.CreatedAt : commentToUpdate.CreatedAt;

            var updatedComment = _commentRepository.Update(commentToUpdate);
            return new CommentDto
            {
                Id = updatedComment.Id,
                Tittle = updatedComment.Tittle,
                Content = updatedComment.Content,
                CreatedAt = updatedComment.CreatedAt
            };
        }

      

        

        public void Delete(int id)
        {
            _commentRepository.Delete(id);
        }
    }
    }
