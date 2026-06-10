using LogicaNegocio.InterfacesServicios;
using LogicaNegocio.ModelosIA;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace LogicaAccesoDatos
{
    public class EvaluadorGemini : IServicioEvaluacionIA
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private const string Modelo = "gemini-2.5-flash";

        public EvaluadorGemini(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Gemini:ApiKey"];
        }

        public ResultadoEvaluacion Evaluar(DatosEvaluacionIA datos)
        {
            // (1) Armo el prompt, metiendo los datos como JSON
            string datosJson = JsonSerializer.Serialize(datos);
            string prompt =
                "Sos un experto en astronomía observacional. " +
                "Evaluá si el equipo es adecuado para observar o fotografiar el objeto celeste, " +
                "según estos datos:\n" + datosJson + "\n" +
                "Respondé si es IDEAL, ADECUADO o NO RECOMENDABLE. " +
                "Si no es IDEAL, explicá el motivo en no más de 300 caracteres.";

            // (2) Armo el cuerpo de la request, OBLIGANDO a Gemini a responder un JSON con forma fija
            var cuerpo = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            indicador = new { type = "string", @enum = new[] { "IDEAL", "ADECUADO", "NO RECOMENDABLE" } },
                            motivo = new { type = "string" }
                        },
                        required = new[] { "indicador", "motivo" }
                    }
                }
            };

            // (3) Hago el POST a Gemini con la API key en el header
            HttpRequestMessage request = new HttpRequestMessage(
                HttpMethod.Post,
                $"v1beta/models/{Modelo}:generateContent");
            request.Headers.Add("x-goog-api-key", _apiKey);
            request.Content = JsonContent.Create(cuerpo);

            HttpResponseMessage respuesta = _http.Send(request);
            respuesta.EnsureSuccessStatusCode();

            // (4) Saco el texto que devolvió Gemini (viene anidado adentro de la respuesta)
            using Stream stream = respuesta.Content.ReadAsStream();
            using JsonDocument doc = JsonDocument.Parse(stream);
            string textoResultado = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            // (5) Ese texto ES un JSON {indicador, motivo} → lo convierto a mi clase
            ResultadoEvaluacion resultado = JsonSerializer.Deserialize<ResultadoEvaluacion>(
                textoResultado,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return resultado;
        }
    }
}