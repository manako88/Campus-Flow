using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//stores the information about one connection:
namespace CampusFlow.Core
{

    public  class Edge
    {
       public string Destination { get; set; }
        public double Meters { get; set; }
        public bool IsBlocked { get; set; }

            public Edge(string destination, double meters, bool isBlocked = false)
            {
                Destination = destination;
                Meters = meters;
                IsBlocked = isBlocked;
            }
        }
}
