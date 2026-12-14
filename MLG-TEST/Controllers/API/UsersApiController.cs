using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MLG_TEST.Services;

namespace MLG_TEST.Controllers.API
{
    [ApiController]
    [Route("api/users")]
    public class UsersApiController : ControllerBase
    {
        private readonly IReqresClient _reqresClient;
        private readonly ILogger<UsersApiController> _logger;
        public UsersApiController(IReqresClient reqresClient, ILogger<UsersApiController> logger)
        {
            _reqresClient = reqresClient;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<ReqresUser>>> GetUsers(int page = 2, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _reqresClient.GetUsersAsync(page, cancellationToken);
                return response.Data ?? new List<ReqresUser>();
            }
            // A timeout also throws TaskCanceledException; a request the caller cancelled is not caught.
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException
                                       && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Could not load page {Page} of users from Reqres.", page);
                return Problem("Could not load users. Please try again later.", statusCode: StatusCodes.Status502BadGateway);
            }
        }
    }
}
