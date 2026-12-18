using ResourceManager = CampusFlow.Core.Resources.ResourceManager;
using CampusFlow.Core.Resources;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.Resources;
using System.Resources;
using System.Security.AccessControl;
using ResourceType = CampusFlow.Core.Resources.ResourceType;
using Xunit;

namespace CampusFlow.Tests;

public class ResourceManagerTests
{
    [Fact]
    public void Add_ValidResource_ReturnsTrue()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        // Act
        bool result = manager.Add(resource);

        // Assert
        Assert.True(result);
        Assert.Equal(1, manager.Count);
    }
    [Fact]
    public void Add_DuplicateId_ReturnsFalse()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        Resource first = new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        Resource second = new Resource(
            "PC-01", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        // Act
        bool firstResult = manager.Add(first);
        bool secondResult = manager.Add(second);

        // Assert
        Assert.True(firstResult);
        Assert.False(secondResult);
        Assert.Equal(1, manager.Count);
    }
    [Fact]
    public void Add_Collision_StoresBothResources()
    {
        // Arrange
        ResourceManager manager = new ResourceManager(1);

        Resource first = new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        Resource second = new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        // Act
        bool firstResult = manager.Add(first);
        bool secondResult = manager.Add(second);

        // Assert
        Assert.True(firstResult);
        Assert.True(secondResult);
        Assert.Equal(2, manager.Count);
    }
    [Fact]
    public void Get_ExistingId_ReturnsCorrectResource()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        manager.Add(resource);

        // Act
        Resource? result = manager.Get("PC-01");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Computer 1", result.Name);
        Assert.Equal("PC-01", result.Id);
    }
    [Fact]
    public void Get_NonExistingId_ReturnsNull()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        // Act
        Resource? result = manager.Get("PC-99");

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public void Get_DifferentCapitalization_ReturnsResource()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        manager.Add(resource);

        // Act
        Resource? result = manager.Get("pc-01");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PC-01", result.Id);
    }
    [Fact]
    public void UpdateStatus_ExistingResource_ChangesStatus()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        manager.Add(resource);

        // Act
        bool result = manager.UpdateStatus(
            "PC-01",
            ResourceStatus.Occupied
        );

        // Assert
        Assert.True(result);
        Assert.Equal(ResourceStatus.Occupied, manager.Get("PC-01")!.Status);
    }
    [Fact]
    public void UpdateStatus_NonExistingResource_ReturnsFalse()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        // Act
        bool result = manager.UpdateStatus(
            "PC-99",
            ResourceStatus.Occupied
        );

        // Assert
        Assert.False(result);
    }
    [Fact]
    public void Remove_ExistingResource_ReturnsTrue()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        manager.Add(resource);

        // Act
        bool result = manager.Remove("PC-01");

        // Assert
        Assert.True(result);
        Assert.Null(manager.Get("PC-01"));
        Assert.Equal(0, manager.Count);
    }
    [Fact]
    public void Remove_NonExistingResource_ReturnsFalse()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        // Act
        bool result = manager.Remove("PC-99");

        // Assert
        Assert.False(result);
        Assert.Equal(0, manager.Count);
    }
    [Fact]
    public void Remove_FromCollisionChain_PreservesOtherResources()
    {
        // Arrange
        ResourceManager manager = new ResourceManager(1);

        Resource first = new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"
        );

        Resource second = new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"
        );

        Resource third = new Resource(
            "PC-03", "Computer 3",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"
        );

        manager.Add(first);
        manager.Add(second);
        manager.Add(third);

        // Act
        bool result = manager.Remove("PC-02");

        // Assert
        Assert.True(result);
        Assert.NotNull(manager.Get("PC-01"));
        Assert.Null(manager.Get("PC-02"));
        Assert.NotNull(manager.Get("PC-03"));
        Assert.Equal(2, manager.Count);
    }
    [Fact]
    public void GetAll_ReturnsAllStoredResources()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        manager.Add(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"
        ));

        manager.Add(new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Occupied, "Library"
        ));

        manager.Add(new Resource(
            "ROOM-01", "Study Room 1",
            ResourceType.Room,
            ResourceStatus.Available, "Library"
        ));

        // Act
        List<Resource> resources = manager.GetAll();

        // Assert
        Assert.Equal(3, resources.Count);
        Assert.Contains(resources, r => r.Id == "PC-01");
        Assert.Contains(resources, r => r.Id == "PC-02");
        Assert.Contains(resources, r => r.Id == "ROOM-01");
    }
    [Fact]
    public void Get_InvalidId_ReturnsNull()
    {
        // Arrange
        ResourceManager manager = new ResourceManager();

        // Act & Assert
        Assert.Null(manager.Get(null));
        Assert.Null(manager.Get(""));
        Assert.Null(manager.Get("   "));
    }
}