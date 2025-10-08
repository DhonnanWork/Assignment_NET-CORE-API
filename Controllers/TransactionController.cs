using Microsoft.AspNetCore.Mvc;

namespace dotnetCRUD_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // CHANGE THIS LINE
    public class TransactionController : ControllerBase
    {
        // THIS IS THE FIX
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "transaction_value1", "transaction_value2" };
        }
    }
}