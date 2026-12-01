using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
// manages the connection
namespace CampusFlow.Core
{
    public class Graph
    {
        private Dictionary<string, List<Edge>> adjacencyList;
        //STRING IS LOCATION NAME AND LIST IS NEIGHBOURING LOC NAME
        Dictionary<string, double> distances = new();

        public Graph()
        {
            //  adjacencyList = new Dictionary<string, List<Edge>>();
            //StringComparer.OrdinalIgnoreCase makes capitalization irrelevant
            // now lib or LIB are same
            adjacencyList = new Dictionary<string, List<Edge>>(StringComparer.OrdinalIgnoreCase);
        }


        public bool AddVertex(string name)
        {

            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }
            name = name.Trim();
            if (adjacencyList.ContainsKey(name))
            {
                return false;
            }

            adjacencyList.Add(name, new List<Edge>());
            return true;
        }

        public bool AddEdge(string source, string destination, double meters)
        {
            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(destination))
            {
                return false;
            }
            source = source.Trim();
            destination = destination.Trim();

            //Check whether both vertices exist.

            if (!adjacencyList.ContainsKey(source) ||
                !adjacencyList.ContainsKey(destination))
            {
                return false;
            }

            //connection already exists from source to destination.
            //reverse connection already exists.

         /*   if (adjacencyList[source].Any(e => e.Destination == destination) ||
        adjacencyList[destination].Any(e => e.Destination == source))
            {
                return false;
            }
         */

            if (adjacencyList[source].Any(e =>
    string.Equals(e.Destination, destination,
    StringComparison.OrdinalIgnoreCase)) ||

    adjacencyList[destination].Any(e =>
    string.Equals(e.Destination, source,
    StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
            // source same as before and destniation as before problem !

            // can be happen that library library 50meter 
            /*if (source == destination)
            {
                return false;
            }
            */
            if (string.Equals(source, destination,
                  StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            if (meters <= 0)
            {
                return false;
            }
            //returnt the first function that satify condtion 
            source = adjacencyList.Keys.First(
    name => string.Equals(name, source,
    StringComparison.OrdinalIgnoreCase));
            //use to see if source nd name are same 
            destination = adjacencyList.Keys.First(
                name => string.Equals(name, destination,
                StringComparison.OrdinalIgnoreCase));

            // get source and destination store as loc name from dict if present 

            adjacencyList[source].Add(
                new Edge(destination, meters));

            adjacencyList[destination].Add(
                new Edge(source, meters));

            return true;
        }
        // mark path wheather its block or not 
        public bool SetBlocked(string source, string destination, bool isBlocked)
        {
            if (string.IsNullOrWhiteSpace(source) ||
    string.IsNullOrWhiteSpace(destination))
            {
                return false;
            }
            source = source.Trim();
            destination = destination.Trim();

            if (!adjacencyList.ContainsKey(source) ||
                !adjacencyList.ContainsKey(destination))
            {
                return false;
            }
/*
            Edge? forwardEdge = adjacencyList[source]
                .Find(e => e.Destination == destination);

            Edge? reverseEdge = adjacencyList[destination]
                .Find(e => e.Destination == source);
*/

// alow to null
            Edge? forwardEdge = adjacencyList[source]
    .Find(e => string.Equals(e.Destination, destination,
    StringComparison.OrdinalIgnoreCase));

            Edge? reverseEdge = adjacencyList[destination]
                .Find(e => string.Equals(e.Destination, source,
                StringComparison.OrdinalIgnoreCase));
            // match done found then null
            if (forwardEdge == null || reverseEdge == null)
            {
                return false;
            }
            //changing the block status 
            //Both directions become blocked. if graph.SetBlocked("Library", "Computer Lab", true);
            forwardEdge.IsBlocked = isBlocked;
            reverseEdge.IsBlocked = isBlocked;

            return true;
        }
        

        public void DisplayGraph()
        {
            foreach (var vertex in adjacencyList)
            {
                Console.WriteLine(vertex.Key + ":");

                foreach (var edge in vertex.Value)
                {
                    Console.WriteLine( edge.Destination + " - " +
                        edge.Meters + "m - Blocked: " +
                        edge.IsBlocked );
                }
            }
        }
        public List<Edge> GetNeighbours(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return new List<Edge>();
            }

            location = location.Trim();

            if (!adjacencyList.ContainsKey(location))
            {
                // why not null it causes problem in foreach 
                return new List<Edge>();
            }

            //  return adjacencyList[location];
            //the problem is this returning the actual list stored inside  graph, not just its information.
            return adjacencyList[location]
                .Select(e => new Edge(e.Destination, e.Meters, e.IsBlocked))
                            .ToList();
            //Copies of their destination, distance and blocked status. og remains same 

        }
        //tolist becz we have edge obj but list<edge> we want 
        // we use copy form so get neightbours doesnot acciendetly change og
        //create copy edge object and convert to list 

        // Finds the shortest path between two campus locations
        public PathResult FindShortestPath(string start, string end)
        {
            // Check whether both locations exist
            if (string.IsNullOrWhiteSpace(start) ||
                 string.IsNullOrWhiteSpace(end) ||
                 !adjacencyList.ContainsKey(start.Trim()) ||
                 !adjacencyList.ContainsKey(end.Trim()))
            {
                return new PathResult();
                //in path.result.cs we can check if its empty or not for not getting inconsistency
            }
            start = start.Trim();
            end = end.Trim();


            //converts the user's input into the exact spelling stored in your graph
            //location==user location input
            start = adjacencyList.Keys.First(location =>
            string.Equals(location, start, StringComparison.OrdinalIgnoreCase));

            end = adjacencyList.Keys.First(location =>
                string.Equals(location, end, StringComparison.OrdinalIgnoreCase));


            //new dict measn new rules

            // Stores the shortest known distance from the starting location
            Dictionary<string, double> distances =
                new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            // Stores the previous location in the shortest route
            Dictionary<string, string> previous =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    
            // Initialize all locations with infinite distance
            foreach (var location in adjacencyList.Keys)
            {
                distances[location] = double.PositiveInfinity;
            }

            // Create our Min-Heap
            MinHeap minHeap = new MinHeap();

            // Starting location has distance 0
            distances[start] = 0;

            // Insert starting location into Min-Heap
            minHeap.Insert(new HeapItem(start, 0));
        
            while (minHeap.Peek() != null)
            {
                // Get the location with the smallest tentative distance
                HeapItem currentItem = minHeap.ExtractMin();
                                   //which campus location to process
                string current = currentItem.Location;

                // Ignore outdated entries
                //its tentative distance.
                if (currentItem.Distance > distances[current])
                {
                    continue;
                }
                //its lazy deletion if 150 after 100 then we need to use 100 
                //We don't need to search inside the heap and remove old entries manually.
            
                if (current == end)
                {
                    break;
                }

                foreach (var edge in adjacencyList[current])
                {
                    // Ignore blocked connections
                    if (edge.IsBlocked)
                    {
                        continue;
                    }
                    //Because the heap item carries the distance associated with the entry  currently processing
                    //skip outdated entries before reaching this code.
                    double newDistance = currentItem.Distance + edge.Meters;

                    if (newDistance < distances[edge.Destination])
                    {
                        distances[edge.Destination] = newDistance;
                        previous[edge.Destination] = current;

                        // Add the improved distance to Min-Heap
                        minHeap.Insert(new HeapItem(edge.Destination, newDistance));
                        //Whenever we find a shorter route, we insert the improved distance into the heap.
                    }
                }

            }
            if (distances[end] == double.PositiveInfinity)
            {
                return new PathResult();
            }
            List<string> path = new List<string>();
            string currentNode = end;
            while (currentNode != start)
            {
                path.Insert(0, currentNode);
                currentNode = previous[currentNode];
            }

            path.Insert(0, start);

            return new PathResult
            {
                Path = path,
                TotalDistance = distances[end],
                Found = true
            };
        }
    }
}
