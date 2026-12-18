using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core.Resources;

public static class ResourceData
{
    public static ResourceCatalog CreateResources()
    {
        ResourceManager manager = new ResourceManager();
        ResourceTrie trie = new ResourceTrie();

        Resource[] resources =
        {
        new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Al-Khawarizmi Institute of Computer Science"
        ),

        new Resource(
            "PC-02",
            "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Occupied,
            "Al-Khawarizmi Institute of Computer Science"
        ),

        new Resource(
            "ROOM-01",
            "Study Room 1",
            ResourceType.Room,
            ResourceStatus.Available,
            "Library"
        ),

        new Resource(
            "ROOM-02",
            "Study Room 2",
            ResourceType.Room,
            ResourceStatus.Maintenance,
            "Library"
        )
    };

        foreach (Resource resource in resources)
        {
            manager.Add(resource);
            trie.Insert(resource);
        }

        return new ResourceCatalog(manager, trie);
    
}
}