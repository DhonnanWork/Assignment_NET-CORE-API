using Microsoft.AspNetCore.Mvc;

namespace dotnetCRUD_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // CHANGE THIS LINE
    public class BudgetController : ControllerBase
    {
        // THIS IS THE FIX
        [HttpGet]
        public IEnumerable<int> Get()
        {
            return new int[] { 100, 250, 50 };
        }
    }
}