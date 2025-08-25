using Finshark.Api.Service.Interfaces;
using Finstark.Api.Dtos.Comment;
using Finstark.Api.Dtos.Stock;
using Finstark.Api.Repository.Interfaces;
using Finstark.Api.Service.Implementations;
using Finstark.Api.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finstark.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost("create-comment")]
        public IActionResult CreateComment(CreateCommentRequestModel model)
        {
            var comment = _commentService.Create(model);
            return Ok(comment);
        }

        [HttpGet("get-all-comment")]
        public IActionResult GetAllComment()
        {
            var comments = _commentService.GetAll();
            return Ok(comments);
        }

        [HttpGet("get-comment-by-id/{id}")]
        public IActionResult GetComment(int id)
        {
            var comment = _commentService.GetById(id);
            if (comment == null)
            {
                return NotFound();
            }
            return Ok(comment);
        }

        [HttpDelete("delete-comment/{id}")]
        public IActionResult DeleteStock(int id)
        {
            _commentService.Delete(id);
            return NoContent();
        }
      
        [HttpPatch("update-comment/{id}")]
        public IActionResult UpdateComment([FromQuery] int id, [FromBody] UpdateCommentRequestModel model)
        {
            var stock = _commentService.Update(id, model);
            return Ok(stock);
        }
    }
}
