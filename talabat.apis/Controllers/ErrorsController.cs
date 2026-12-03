using Microsoft.AspNetCore.Mvc;
using talabat.apis.Errors;

namespace talabat.apis.Controllers
{
    [Route("errors/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]   // hide it from Swagger (it is required with a catch-all route)
    public class ErrorsController : ControllerBase
    {
        public IActionResult Error(int code)
        {
            return new ObjectResult(new ApiErrorResponse(code))
            {
                StatusCode = code
            };
        }
    }
}