using AuthApp_Api.Models;
using AuthApp_Api.Services;
using AuthApp_Api.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace AuthApp_Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        public AuthenticationController(IUserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost("reset-password")]
        [SwaggerOperation(Summary = "Resets Password")]
        [SwaggerResponse(StatusCodes.Status200OK, Description = "Reset Password Sucessful", Type = typeof(Msg))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, Description = "Unable to reset password", Type = typeof(ErrorMsg))]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, Description = "Invalid Properties", Type = typeof(ErrorMsg))]
        public async Task<IActionResult> ResetPasswordAsync([FromForm] ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _userService.ResetPasswordAsync(model);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            return BadRequest(ErrorMsg.InvalidProperties);
        }

        [HttpPost("forgetpassword")]
        [SwaggerOperation(Summary = "Forget Password")]
        [SwaggerResponse(StatusCodes.Status200OK, Description = " Password changed Sucessful", Type = typeof(Msg))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, Description = "Unable to reset password", Type = typeof(ErrorMsg))]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, Description = "Invalid Properties", Type = typeof(ErrorMsg))]
        public async Task<IActionResult> ForgetPasswordAsync(string email)
        {
            if(string.IsNullOrEmpty(email))
            {
                return NotFound();    
            }
            var result = await _userService.ForgetPasswordAsync(email); 
            if(result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("confirm-email")]
        [SwaggerOperation(Summary = "Confirm Email")]
        [SwaggerResponse(StatusCodes.Status200OK, Description = "Email Confirm successfully", Type = typeof(Msg))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, Description = "Unable to confirm email", Type = typeof(ErrorMsg))]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, Description = "Invalid Properties", Type = typeof(ErrorMsg))]
        public async Task<IActionResult> ConfirmEmailAsync(string userId, string token)
        {
            if(string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                return NotFound();
            }
            var result  = await _userService.ConfirmEmailAsync(userId, token);
            if (result.IsSuccess)
            {
                return Redirect($"{_configuration["appURL"]}/confirmemail.html");
            }
            return BadRequest(result);
        }

        [HttpPost("Register")]    
        [SwaggerOperation(Summary = "Register")]
        [SwaggerResponse(StatusCodes.Status200OK, Description = "Registeration Successful", Type = typeof(Msg))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, Description = "Unable to register user", Type = typeof(ErrorMsg))]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, Description = "Invalid Properties", Type = typeof(ErrorMsg))]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _userService.RegisterUserAsync(model);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            return BadRequest(ErrorMsg.InvalidProperties);
        }

        [HttpPost("Login")]
        [SwaggerOperation(Summary = "Login")]
        [SwaggerResponse(StatusCodes.Status200OK, Description = "Login Successful", Type = typeof(Msg))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, Description = "Unable to login user", Type = typeof(ErrorMsg))]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, Description = "Invalid Properties", Type = typeof(ErrorMsg))]
        public  async Task<IActionResult> LoginAsync([FromBody] LoginViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result  = await _userService.LoginUserAsync(model);
                    if (result.IsSuccess)
                    {
                        return Ok(result);
                    }

                    return BadRequest(result);
                }
                return BadRequest(ErrorMsg.InvalidProperties);
            }
            catch (Exception)
            {
                throw;
            }

        }

    }
}
