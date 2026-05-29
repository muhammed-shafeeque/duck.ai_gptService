using duck_gptService.Modal.Request;
using duck_gptService.Modal.Responce;
using Microsoft.AspNetCore.Mvc;

namespace duck_gptService.Service.Interface
{
    public interface IollamaService
    {
        Task<ollamaResponseEntity> Generate(ollamaRequestEntity request);
    }
}
