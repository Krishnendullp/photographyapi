using CaptureCore.REPO.Interface;
using CaptureCore.REPO.ListViewModel;
using CaptureCore.REPO.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace CaptureCore.API.Controllers.User;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ILoginService _service;

    public UserController(ILoginService service)
    {
        _service = service;
    }

    // 🔐 LOGIN API
    [HttpPost("login")]
    public UserViewModel Login(UserViewModel model)
    {   
      return _service.LoginUser(model);      
    }

    [HttpPost("getAllCategories")]
    public CategoriesListViewModel GetAllCategories(CategoriesViewModel model)
    {
        return _service.GetAllCategories(model);
    }
}
