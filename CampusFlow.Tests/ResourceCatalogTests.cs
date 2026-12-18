using CampusFlow.Core;
using CampusFlow.Core.Resources;
using Xunit;

namespace CampusFlow.Tests;

public class ResourceCatalogTests
{
    [Fact]
    public void FindNearestAvailable_ReturnsNearestResource()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Computer Lab");

        graph.AddEdge("Library", "Room A", 100);
        graph.AddEdge("Library", "Computer Lab", 200);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room A"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Computer Lab"));

        ResourceTrie trie = new ResourceTrie();

        ResourceCatalog catalog = new ResourceCatalog(manager, trie);

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-01", result.Resource.Id);
        Assert.Equal(100, result.TotalDistance);
        Assert.Equal("Library", result.Path[0]);
        Assert.Equal("Room A", result.Path[^1]);
    }
    [Fact]
    public void FindNearestAvailable_IgnoresOccupiedResources()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Room B");

        graph.AddEdge("Library", "Room A", 50);
        graph.AddEdge("Library", "Room B", 100);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Occupied,
            "Room A"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room B"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-02", result.Resource.Id);
        Assert.Equal(100, result.TotalDistance);
    }
    [Fact]
    public void FindNearestAvailable_IgnoresMaintenanceResources()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Room B");

        graph.AddEdge("Library", "Room A", 50);
        graph.AddEdge("Library", "Room B", 100);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Maintenance,
            "Room A"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room B"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-02", result.Resource.Id);
        Assert.Equal(100, result.TotalDistance);
    }
    [Fact]
    public void FindNearestAvailable_FiltersByResourceType()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Computer Lab");

        graph.AddEdge("Library", "Room A", 50);
        graph.AddEdge("Library", "Computer Lab", 100);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "ROOM-01", "Study Room 1",
            ResourceType.Room,
            ResourceStatus.Available,
            "Room A"));

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Computer Lab"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-01", result.Resource.Id);
        Assert.Equal(ResourceType.Computer, result.Resource.Type);
        Assert.Equal(100, result.TotalDistance);
    }
    [Fact]
    public void FindNearestAvailable_NoAvailableResources_ReturnsNull()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Computer Lab");

        graph.AddEdge("Library", "Computer Lab", 100);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Occupied,
            "Computer Lab"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Maintenance,
            "Computer Lab"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public void FindNearestAvailable_IgnoresUnreachableResources()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Room B");

        graph.AddEdge("Library", "Room B", 150);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room A"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room B"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-02", result.Resource.Id);
        Assert.Equal(150, result.TotalDistance);
    }
    [Fact]
    public void FindNearestAvailable_AllResourcesUnreachable_ReturnsNull()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Room B");

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room A"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room B"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public void FindNearestAvailable_SameLocation_ReturnsZeroDistance()
    {
        // Arrange
        Graph graph = new Graph();
        graph.AddVertex("Library");

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "ROOM-01", "Study Room 1",
            ResourceType.Room,
            ResourceStatus.Available,
            "Library"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Room);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ROOM-01", result.Resource.Id);
        Assert.Equal(0, result.TotalDistance);
        Assert.Equal(new List<string> { "Library" }, result.Path);
    }
    [Fact]
    public void FindNearestAvailable_BlockedRoute_SelectsNextNearestResource()
    {
        // Arrange
        Graph graph = new Graph();

        graph.AddVertex("Library");
        graph.AddVertex("Room A");
        graph.AddVertex("Room B");

        graph.AddEdge("Library", "Room A", 100);
        graph.AddEdge("Library", "Room B", 150);

        graph.SetBlocked("Library", "Room A", true);

        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room A"));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Room B"));

        ResourceCatalog catalog = new ResourceCatalog(
            manager, new ResourceTrie());

        // Act
        ResourceSearchResult? result = catalog.FindNearestAvailable(
            graph, "Library", ResourceType.Computer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-02", result.Resource.Id);
        Assert.Equal(150, result.TotalDistance);
    }
}