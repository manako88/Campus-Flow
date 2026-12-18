using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CampusFlow.Core.Resources;




public class Resource
{
    public string Id { get; set; }
    public string Name { get; set; }
    public ResourceType Type { get; set; }
    public ResourceStatus Status { get; set; }
    public string Location { get; set; }

    public Resource(
        string id,
        string name,
        ResourceType type,
        ResourceStatus status,
        string location)
    {
        Id = id;
        Name = name;
        Type = type;
        Status = status;
        Location = location;
    }
}