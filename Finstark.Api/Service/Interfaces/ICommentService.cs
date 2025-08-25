using Finstark.Api.Dtos.Comment;

namespace Finshark.Api.Service.Interfaces
{
    public interface ICommentService
    {
        CommentDto Create(CreateCommentRequestModel model);
        CommentDto GetById(int id);

        IEnumerable<CommentDto> GetAll();
        CommentDto Update(int id, UpdateCommentRequestModel model);
        void Delete(int id);
    }
}
