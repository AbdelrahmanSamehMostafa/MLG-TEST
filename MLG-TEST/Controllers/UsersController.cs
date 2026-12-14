using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MLG_TEST.Services;

namespace MLG_TEST.Controllers
{
    public class UsersController : Controller
    {
        private readonly IReqresClient _reqresClient;
        private readonly ILogger<UsersController> _logger;
        public UsersController(IReqresClient reqresClient, ILogger<UsersController> logger)
        {
            _reqresClient = reqresClient;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int page = 2, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _reqresClient.GetUsersAsync(page, cancellationToken);
                return View(response);
            }
            // A timeout also throws TaskCanceledException; a request the browser cancelled is not caught.
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException
                                       && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Could not load page {Page} of users from Reqres.", page);
                ViewData["Error"] = "Could not load users. Please try again later.";
                return View(new ReqresResponse<List<ReqresUser>>());
            }
        }
    }
}
