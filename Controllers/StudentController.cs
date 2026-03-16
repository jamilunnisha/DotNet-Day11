using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    [HttpGet]
    public string GetStudent()
    {
        return "Student API working";
    }
}