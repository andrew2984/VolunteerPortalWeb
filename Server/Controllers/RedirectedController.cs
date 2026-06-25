using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VolunteerPortal.Server.Services;
using VolunteerPortal.Shared;

[Route("api/[controller]")]
[ApiController]
public class RedirectedController(RiskScoreService riskScoreService, AuthDbService authDbService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Redirected()
    {
        var user = HttpContext.User;

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var loginContext = JsonSerializer.Deserialize<LoginContext>(user.Claims.First().Value, options);
        var latestLogin = await authDbService.GetLatestLoginContext(loginContext.Email);

        if (latestLogin != null)
        {
            loginContext.UserId = latestLogin.UserId;
        }

        var score = riskScoreService.CalculateRiskScore(loginContext, latestLogin);



        await authDbService.UpsertUserLogin(loginContext);

        return Redirect("/Events");
    }
}