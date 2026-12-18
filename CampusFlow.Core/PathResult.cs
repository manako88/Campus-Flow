using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core
{
    public class PathResult
    {
        public List<string> Path { get; set; } = new List<string>();

        public double TotalDistance { get; set; }

        public bool Found { get; set; }

    }

}
