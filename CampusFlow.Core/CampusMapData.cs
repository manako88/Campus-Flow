using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using System.Globalization;
using System.IO;


//the information about our campus.
namespace CampusFlow.Core
{
    public class CampusMapData
    {
       
          public Graph CreateMap()
        {
            Graph graph = new Graph();

            string locationsPath = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Locations.csv"
            );

            string distancesPath = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Distance.csv"
            );

            LoadLocations(graph, locationsPath);
            LoadDistances(graph, distancesPath);

            return graph;
       
        }
        public void LoadLocations(Graph graph, string filePath)
        {
            using var reader = new StreamReader(filePath);

            using var csv = CsvReader.Create(reader);

            int nameIndex = csv.GetFieldIndex("Name");

            while (csv.Read())
            {
                string name = csv.GetString(nameIndex);

                graph.AddVertex(name);
            }
        }
        public void LoadDistances(Graph graph, string filePath)
        {
            using var reader = new StreamReader(filePath);

            using var csv = CsvReader.Create(reader);

            int fromIndex = csv.GetFieldIndex("From");
            int toIndex = csv.GetFieldIndex("To");
            int distanceIndex = csv.GetFieldIndex("Distance (m)");

            while (csv.Read())
            {
                string from = csv.GetString(fromIndex);
                string to = csv.GetString(toIndex);
                double meters = csv.Parse<double>(distanceIndex);

                graph.AddEdge(from, to, meters);
            }
        }
    }

}
