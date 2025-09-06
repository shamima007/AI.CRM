using AI.CRM.Application.Member.ChangeEmail;
using AI.CRM.Application.Member.CreateMember;
using AI.CRM.Application.Member.GetMember;
using AI.CRM.Application.Member.Shared;
using AI.CRM.Application.Member.VerifyEmail;
using MassTransit.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace AI.CRM.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [SwaggerTag("Handles all operations related to Members, including retrieval, creation, email change, and email verification.")]
    public class MembersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MembersController(IMediator mediator)
            => _mediator = mediator;

        [HttpGet("{MemberId}")]
        [SwaggerOperation(Summary = "Retrieves Member data")]
        [ProducesResponseType(typeof(MemberDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMember([FromRoute] GetMemberQuery query)
        {
            var client = _mediator.CreateRequestClient<GetMemberQuery>();
            var response = await client.GetResponse<MemberDto>(query);
            return Ok(response.Message);
        }

        [HttpPost()]
        [SwaggerOperation(Summary = "Creates a new Member")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateMember(CreateMemberCommand command)
        {
            var client = _mediator.CreateRequestClient<CreateMemberCommand>();
            var response = await client.GetResponse<CreateMemberCommandResponse>(command);
            return CreatedAtAction(nameof(GetMember), new { MemberId = response.Message.Id }, response.Message);
        }

        [HttpPost("change-email")]
        [SwaggerOperation(Summary = "Changes the Member's email")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> ChangeEmail(ChangeEmailCommand command)
        {
            await _mediator.Send<ChangeEmailCommand>(command);
            return NoContent();
        }

        [HttpPost("verify-email")]
        [SwaggerOperation(Summary = "Verifies the Member's email")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> VerifyEmail(VerifyEmailCommand command)
        {
            await _mediator.Send<VerifyEmailCommand>(command);
            return NoContent();
        }

    }
}
