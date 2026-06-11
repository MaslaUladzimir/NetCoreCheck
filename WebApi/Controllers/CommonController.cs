using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    // here I can do some funcy staff
    // like configure common routing or configure common AUTH

    [ApiController]
    [Route("api/[controller]")]
    public class CommonController : ControllerBase
    {
    }
}
