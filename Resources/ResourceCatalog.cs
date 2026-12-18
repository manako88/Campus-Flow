using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core.Resources;

public class ResourceCatalog
{
    public ResourceManager Manager { get; }
    public ResourceTrie Trie { get; }

    public ResourceCatalog(ResourceManager manager, ResourceTrie trie)
    {
        Manager = manager;
        Trie = trie;
    }
    public ResourceSearchResult? FindNearestAvailable(
    Graph graph,
    string currentLocation,
    ResourceType type)
    {
        List<Resource> resources = Manager.GetAll();
        resources = resources
    .Where(resource => resource.Type == type)
    .ToList();

        resources = resources
    .Where(resource => resource.Status == ResourceStatus.Available)
    .ToList();

        ResourceSearchResult? nearestResource = null;
        double shortestDistance = double.PositiveInfinity;

        foreach (Resource resource in resources)
        {
            PathResult pathResult = graph.FindShortestPath(
    currentLocation,
    resource.Location
);
            if (!pathResult.Found)
            {
                continue;
            }

            if (pathResult.TotalDistance < shortestDistance)
            {
                shortestDistance = pathResult.TotalDistance;
                nearestResource = new ResourceSearchResult(
    resource,
    pathResult.TotalDistance,
    pathResult.Path
);
            }

        }

        return nearestResource;
    }
}

