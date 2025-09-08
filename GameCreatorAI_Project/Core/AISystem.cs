using System;
using GameCreatorAI.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GameCreatorAI.Core
{
    public class AISystem
    {
        private readonly NodeManager nodeManager;
        private readonly SecurityManager security;
        private readonly APIService apiService;

        public AISystem(NodeManager nm, SecurityManager sm, APIService api)
        {
            this.nodeManager = nm;
            this.security = sm;
            this.apiService = api;
        }

        public string GenerateCode(string description)
        {
            string code = string.Format("// Código generado para: {0}\nConsole.WriteLine(\"Acción generada\");", description);

            if (!security.ValidateScript(code))
                return "// Script inválido, bloqueado por seguridad.";

            return code;
        }

        public void GenerateNode(string nodeType)
        {
            Console.WriteLine(string.Format("IA generando nodo de tipo: {0}", nodeType));
            nodeManager.AddNode(nodeType);
        }

        public async Task FetchDataFromAPI(string query)
        {
            Console.WriteLine(string.Format("IA obteniendo datos de API para: {0}", query));
            string data = await apiService.FetchDataAsync(query);
            Console.WriteLine(string.Format("Datos recibidos de la API: {0}", data));
        }

        public List<string> GetNodes()
        {
            return nodeManager.GetNodes();
        }
    }
}
