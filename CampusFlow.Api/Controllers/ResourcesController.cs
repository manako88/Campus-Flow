using CampusFlow.Core;
using CampusFlow.Core.Resources;
using Microsoft.AspNetCore.Mvc;
using CampusFlow.Api.DTOs;

namespace CampusFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly ResourceCatalog _catalog;
    private readonly Graph _graph;
    public ResourcesController(ResourceCatalog catalog, Graph graph)
    {
        _catalog = catalog;
        _graph = graph;
    }
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResourceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetResource(string id)
    {
        Resource? resource = _catalog.Manager.Get(id);

        if (resource == null)
            return NotFound(new { message = "Resource not found." });

        return Ok(ToResponse(resource));
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(List<ResourceResponse>), StatusCodes.Status200OK)]
    public IActionResult SearchResources(string prefix)
    {
        List<Resource> resources = _catalog.Trie.Search(prefix);

        return Ok(resources.Select(ToResponse).ToList());
    }
    [HttpGet]
    [ProducesResponseType(typeof(List<ResourceResponse>), StatusCodes.Status200OK)]
    public IActionResult GetAllResources()
    {
        List<Resource> resources = _catalog.Manager.GetAll();

        return Ok(resources.Select(ToResponse).ToList());
    }
    [HttpGet("nearest")]
    [ProducesResponseType(typeof(NearestResourceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult FindNearestResource(
    string currentLocation,
    ResourceType type)
    {
        ResourceSearchResult? result = _catalog.FindNearestAvailable(
            _graph,
            currentLocation,
            type
        );

        if (result == null)
            return NotFound(new { message = "No available resource found." });

        return Ok(ToResponse(result));
    }
    private static ResourceResponse ToResponse(Resource resource)
    {
        return new ResourceResponse
        {
            Id = resource.Id,
            Name = resource.Name,
            Type = resource.Type,
            Status = resource.Status,
            Location = resource.Location
        };
    }
    private static NearestResourceResponse ToResponse(ResourceSearchResult result)
    {
        return new NearestResourceResponse
        {
            Resource = ToResponse(result.Resource),
            TotalDistance = result.TotalDistance,
            Path = result.Path
        };
    }

}
