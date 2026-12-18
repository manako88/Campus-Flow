namespace CampusFlow.Api.DTOs;

public class NearestResourceResponse
{
    public ResourceResponse Resource { get; set; } = null!;

    public double TotalDistance { get; set; }

    public List<string> Path { get; set; } = new();
}
