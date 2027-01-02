using Microsoft.AspNetCore.Mvc;

namespace GhaLab.Api.Controllers;

[ApiController]
[Route("files")]
public class FilesController : ControllerBase
{
    [HttpGet]
    public IActionResult Get(string name)
    {
        if (name.Contains("..") || name.Contains('/') || name.Contains('\\')
            || Path.IsPathRooted(name))
        {
            return BadRequest();
        }

        return Content(System.IO.File.ReadAllText(Path.Combine("data", name)));
    }
}