using Microsoft.AspNetCore.Mvc;

namespace GhaLab.Api.Controllers;

[ApiController]
[Route("files")]
public class FilesController : ControllerBase
{
    [HttpGet]
    public IActionResult Get(string name)
    {
        var root = Path.GetFullPath("data") + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(Path.Combine(root, name));

        if (!path.StartsWith(root, StringComparison.Ordinal))
            return BadRequest();

        return Content(System.IO.File.ReadAllText(path));
    }
}