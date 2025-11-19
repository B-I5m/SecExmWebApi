using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public UsersController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("upload-avatar")]
    public async Task<IActionResult> UploadAvatar([FromForm] IFormFile avatar)
    {
        if (avatar == null || avatar.Length == 0)
            return BadRequest("Файл не найден");


        string uploadPath = Path.Combine(_env.WebRootPath, "avatars");
        Directory.CreateDirectory(uploadPath);


        string fileName = Guid.NewGuid() + Path.GetExtension(avatar.FileName);
        string filePath = Path.Combine(uploadPath, fileName);


        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await avatar.CopyToAsync(stream);
        }

        string fileUrl = $"{Request.Scheme}://{Request.Host}/avatars/{fileName}";

        return Ok(new
        {
            message = "Avatar uploaded successfully",
            url = fileUrl
        });
    }
}