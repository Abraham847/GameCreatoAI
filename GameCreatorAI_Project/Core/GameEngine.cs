
using System;
using System.Collections.Generic;

namespace GameCreatorAI.Core
{
    public class GameEngine
    {
        public string GameName { get; set; } = "";
        public List<string> Levels { get; set; } = [];

        public void StartGame()
        {
            Console.WriteLine($"Iniciando {GameName}...");
            foreach (var level in Levels)
            {
                Console.WriteLine($"Cargando nivel: {level}");
            }
        }
    }
}
