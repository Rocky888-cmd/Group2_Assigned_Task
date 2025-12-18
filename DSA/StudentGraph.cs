using System.Collections.Generic;

namespace StudentManagementSystem
{
    public class StudentGraph
    {
        private Dictionary<string, List<string>> adjacencyList = new();

        public void AddStudent(string id)
        {
            if (!adjacencyList.ContainsKey(id))
                adjacencyList[id] = new List<string>();
        }

        public void AddConnection(string a, string b)
        {
            AddStudent(a);
            AddStudent(b);
            adjacencyList[a].Add(b);
            adjacencyList[b].Add(a);
        }

        public List<string> BFS(string start)
        {
            List<string> result = new();
            if (!adjacencyList.ContainsKey(start)) return result;

            Queue<string> q = new();
            HashSet<string> visited = new();

            q.Enqueue(start);
            visited.Add(start);

            while (q.Count > 0)
            {
                string cur = q.Dequeue();
                result.Add(cur);

                foreach (var n in adjacencyList[cur])
                    if (!visited.Contains(n))
                    {
                        visited.Add(n);
                        q.Enqueue(n);
                    }
            }
            return result;
        }
    }
}
