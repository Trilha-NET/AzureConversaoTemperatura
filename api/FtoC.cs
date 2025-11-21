using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ConversaoTemperatura
{
    public static class FtoC
    {
        [FunctionName("FtoC")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Função C# HTTP trigger processou uma requisição para conversão de temperatura.");

            // 1. Tenta obter o valor 'fahrenheit' da Query String (ex: ?fahrenheit=68)
            string fahrenheitQuery = req.Query["fahrenheit"];

            // 2. Tenta obter o valor 'fahrenheit' do corpo da requisição (se for POST)
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = null;
            try
            {
                data = JsonConvert.DeserializeObject(requestBody);
            }
            catch (JsonException) { /* Ignora se o corpo não for JSON */ }

            // 3. Prioriza o valor da Query String, depois o do corpo
            string fahrenheitInput = fahrenheitQuery ?? data?.fahrenheit?.ToString();
            
            double fahrenheitValue;
            double celsiusValue;

            // 4. Valida e tenta converter a entrada para um número (double)
            if (string.IsNullOrEmpty(fahrenheitInput) || !double.TryParse(fahrenheitInput, out fahrenheitValue))
            {
                return new BadRequestObjectResult(
                    "Por favor, passe uma temperatura 'fahrenheit' válida na string de consulta ou no corpo da requisição."
                );
            }

            // 5. Realiza o cálculo da conversão: C = (F - 32) * 5 / 9
            // Usamos 5.0 / 9.0 para garantir a divisão de ponto flutuante
            celsiusValue = (fahrenheitValue - 32) * (5.0 / 9.0);

            // 6. Prepara a mensagem de resposta
            string responseMessage = $"Conversão de temperatura bem-sucedida: {fahrenheitValue:F2}°F é igual a {celsiusValue:F2}°C.";

            // 7. Retorna o resultado
            return new OkObjectResult(responseMessage);
        }
    }
}
