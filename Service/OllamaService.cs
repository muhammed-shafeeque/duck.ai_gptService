using duck_gptService.Modal.Request;
using duck_gptService.Modal.Responce;
using duck_gptService.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace duck_gptService.Service
{
    public class OllamaService: IollamaService
    {
        private readonly HttpClient _httpClient;

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

       public async Task<ollamaResponseEntity> Generate(ollamaRequestEntity request)
        {

            var payload = new
            {
                model = request.Model,
                prompt = request.Prompt,
                stream = false
            };

            var json = JsonConvert.SerializeObject(payload);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                "http://localhost:11434/api/generate",
                content
            );

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();

            dynamic obj = JsonConvert.DeserializeObject(result);

            return new ollamaResponseEntity
            {
                Response = obj.response
            };


        }
    }
}

    

