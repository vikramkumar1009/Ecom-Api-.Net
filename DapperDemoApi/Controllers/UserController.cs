using DapperDemoApi.Modeldto;
using DapperDemoInterface.UserInterface;
using DapperDemoModel.Model;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly Iuser _iuser;
    private readonly IWebHostEnvironment _env;

    public UserController(Iuser iuser, IWebHostEnvironment env)
    {
        _iuser = iuser;
        _env = env;
    }

    [HttpPost("adduser")]
    public async Task<IActionResult> AddUser([FromForm] Userdto userdto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (userdto.Image == null || userdto.Image.Length == 0)
            return BadRequest("Image file is required.");

        if (!userdto.Image.ContentType.StartsWith("image/"))
            return BadRequest("Only image files are allowed.");

       
        var dto = new User
        {
            Name = userdto.Name,
            Email = userdto.Email,
            Contact = userdto.Contact,
            Address = userdto.Address,
            Role = userdto.Role,
            Password = userdto.Password,
        };

        byte[] fileData;


        using (var ms = new MemoryStream())
        {
            await userdto.Image.CopyToAsync(ms);
            fileData = ms.ToArray();
        }


        var addedUser = await _iuser.addUser(fileData, userdto.Image.FileName, dto);

        return Ok(new
        {
            message = "User added successfully",
            user = addedUser
        });
    }



    [HttpPut("update_user")]
    public async Task<IActionResult> UpdateUser(
      [FromForm] Userdto userdto,
      [FromQuery] int id)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (userdto.Image == null || userdto.Image.Length == 0)
            return BadRequest("Image file is required.");

        if (!userdto.Image.ContentType.StartsWith("image/"))
            return BadRequest("Only image files are allowed.");

  
        var dto = new UserUpdateDto
        {
            Name = userdto.Name,
            Email = userdto.Email,
            Contact = userdto.Contact,
            Address = userdto.Address,
            Role = userdto.Role,
            Password = userdto.Password,
        };

        byte[] fileData;


        using (var ms = new MemoryStream())
        {
            await userdto.Image.CopyToAsync(ms);
            fileData = ms.ToArray();
        }


        var addedUser = await _iuser.updateUser(fileData, userdto.Image.FileName, dto,id);

        return Ok(new
        {
            message = "User added successfully",
            user = addedUser
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("deleteuser/{id}")]
    public async Task<IActionResult> deleteUser(int id)
    {
        var result = await _iuser.DeleteUser(id);
        return Ok("user deleted");
    }

    [HttpGet("getalluser")]
    public async Task<IActionResult> getallUser()
    {
        var result = await _iuser.getallUser();
        return Ok(result);
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("getuserbyid")]
    public async Task<IActionResult> getUserbyid(int id)
    {
        var result = await _iuser.getUserbyid(id);
        return Ok(result);
    }
}
