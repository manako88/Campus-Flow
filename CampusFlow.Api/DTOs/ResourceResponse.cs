using CampusFlow.Core.Resources;


namespace CampusFlow.Api.DTOs;

public class ResourceResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ResourceType Type { get; set; }
    public ResourceStatus Status { get; set; }
    public string Location { get; set; } = string.Empty;
}