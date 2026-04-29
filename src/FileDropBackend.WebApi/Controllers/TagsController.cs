using FileDropBackend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileDropBackend.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController(ITagService tagService) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetTags()
	{
		var tags = await tagService.GetAllTagsAsync();
		return Ok(tags);
	}
}