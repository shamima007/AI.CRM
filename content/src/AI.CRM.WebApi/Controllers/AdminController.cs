using AI.CRM.Application.Order.BrowseMembers;
using MassTransit.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace AI.CRM.WebApi.Controllers
{
    [ApiController]
    [Authorize(Policy = "AdminPolicy")]
    [Route("api/[controller]")]
    [SwaggerTag("Admin operations (Member management)")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
            => _mediator = mediator;


        [HttpPost("browse-Members")]
        [SwaggerOperation(Summary = "Browse Members")]
        [ProducesResponseType(typeof(BrowseMembersDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> BrowseMembers([FromBody] BrowseMembersQuery query)
        {
            var client = _mediator.CreateRequestClient<BrowseMembersQuery>();
            var response = await client.GetResponse<BrowseMembersDto>(query);
            return Ok(response.Message);
        }
    }
}
