using CampusFlow.Core;
using CampusFlow.Core.Resources;
using Microsoft.AspNetCore.Mvc;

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
    public IActionResult GetResource(string id)
    {
        Resource? resource = _catalog.Manager.Get(id);

        if (resource == null)
            return NotFound(new { message = "Resource not found." });

        return Ok(resource);
    }

    [HttpGet("search")]
    public IActionResult SearchResources(string prefix)
    {
        List<Resource> resources = _catalog.Trie.Search(prefix);

        return Ok(resources);
    }
    [HttpGet]
    public IActionResult GetAllResources()
    {
        List<Resource> resources = _catalog.Manager.GetAll();

        return Ok(resources);
    }
    [HttpGet("nearest")]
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

        return Ok(result);
    }

}
