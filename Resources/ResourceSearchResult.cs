using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core.Resources;

public class ResourceSearchResult
{
    public Resource Resource { get; set; }

    public double TotalDistance { get; set; }

    public List<string> Path { get; set; }

    public ResourceSearchResult(
        Resource resource,
        double totalDistance,
        List<string> path)
    {
        Resource = resource;
        TotalDistance = totalDistance;
        Path = path;
    }
}