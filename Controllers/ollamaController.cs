using duck_gptService.Modal.Request;
using duck_gptService.Service;
using duck_gptService.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace duck_gptService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ollamaController : ControllerBase
    {
        private readonly IollamaService _iollamaService;
        public ollamaController(IollamaService iollamaService)
        {
            _iollamaService = iollamaService;
        }


        [HttpPost]
        public async Task<IActionResult> Generate(ollamaRequestEntity request)
        {
            if (request == null || request.Prompt == null)
            {
                return BadRequest("Prompt is required!");
            }
            else
            {
                var response = await _iollamaService.Generate(request);
                return Ok(response);
            }

        }
    }
}
