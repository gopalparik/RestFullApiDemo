using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestFullApiDemo.Models;

namespace RestFullApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        [HttpGet("{id1:int}/{name=mohan}")]
        public async Task<IActionResult> Test(int id1,string name)
        {
            return Ok();
        }
        [HttpPost("{id1:int}")]
        public async Task<IActionResult> Post(int id1,[FromBody]Test test)
        {
            return Ok();
        }
    }
}
