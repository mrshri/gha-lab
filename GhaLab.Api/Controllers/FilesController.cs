using Microsoft.AspNetCore.Mvc;

namespace GhaLab.Api.Controllers;

[ApiController]
[Route("files")]
public class FilesController : ControllerBase
{
    [HttpGet]
    public string Get(string name) =>
        System.IO.File.ReadAllText(Path.Combine("data", name));
}