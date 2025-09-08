using System.Threading.Tasks;
using System;

namespace GameCreatorAI.Core
{
    public class APIService
    {
        public async Task<string> FetchDataAsync(string apiEndpoint)
        {
            // Simula una llamada de red con un retraso.
            await Task.Delay(100); 

            // Devuelve un resultado JSON de ejemplo de una manera más compatible.
            return string.Format("{{\"data\": \"Datos para {0}\"}}", apiEndpoint);
        }
    }
}
