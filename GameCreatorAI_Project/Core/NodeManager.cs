using System.Collections.Generic;
using System;

namespace GameCreatorAI.Core
{
    public class NodeManager
    {
        private readonly List<string> nodes = [];

        public void AddNode(string node)
        {
            nodes.Add(node);
        }

        public List<string> GetNodes()
        {
            return nodes;
        }

        public void ListNodes()
        {
            Console.WriteLine("Nodos existentes:");
            foreach (var n in nodes)
                Console.WriteLine(n);
        }
    }
}
