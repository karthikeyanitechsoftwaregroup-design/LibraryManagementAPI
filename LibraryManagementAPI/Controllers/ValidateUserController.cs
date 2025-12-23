using LibraryManagement.Models;
using LibraryManagementAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using NLog;

namespace LibraryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ValidateUserController : ControllerBase
    {
        private readonly IValidateUser _repo;
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        public ValidateUserController(IValidateUser repo)
        {
            _repo = repo;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] ValidateUserModel model)
        {
            logger.Info("Login request received for username: {0}", model?.Username);

            try
            {
                string message = _repo.ValidateUser(model.Username, model.Password);

                int statusCode = 500;
                string cleanMessage = "Internal server error";

                if (!string.IsNullOrEmpty(message))
                {
                    var parts = message.Split('-', 2);

                    if (parts.Length > 0)
                        int.TryParse(parts[0].Trim(), out statusCode);

                    if (parts.Length > 1)
                        cleanMessage = parts[1].Trim();
                }

                if (statusCode == 200)
                {
                    logger.Info("User login successful for username: {0}", model.Username);
                }
                else
                {
                    logger.Warn("Login failed for username: {0}. Reason: {1}", model.Username, cleanMessage);
                }

                return Ok(new
                {
                    statusCode = statusCode,
                    resultMessage = cleanMessage,
                    redirectUrl = Url.Action("Dashboard", "Dashboard")
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Exception occurred during login for username: {0}", model?.Username);

                return Ok(new
                {
                    statusCode = 500,
                    resultMessage = "Internal server error"
                });
            }
        }
    }
}
