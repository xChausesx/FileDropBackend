using FileDropBackend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileDropBackend.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController(IAuditService auditService) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetAuditLog()
	{
		var logs = await auditService.GetAuditLogsAsync();
		return Ok(logs);
	}
}