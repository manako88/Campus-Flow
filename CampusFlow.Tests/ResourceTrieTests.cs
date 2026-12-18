using CampusFlow.Core.Resources;
using Xunit;

namespace CampusFlow.Tests;

public class ResourceTrieTests
{
    [Fact]
    public void Insert_AndSearch_ExistingName_ReturnsResource()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        // Act
        trie.Insert(resource);
        List<Resource> results = trie.Search("Computer 1");

        // Assert
        Assert.Single(results);
        Assert.Equal("PC-01", results[0].Id);
    }
    [Fact]
    public void Search_Prefix_ReturnsAllMatchingResources()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        Resource first = new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available, "Library");

        Resource second = new Resource(
            "PC-02", "Computer 2",
            ResourceType.Computer,
            ResourceStatus.Occupied, "Library");

        Resource third = new Resource(
            "ROOM-01", "Study Room 1",
            ResourceType.Room,
            ResourceStatus.Available, "Library");

        trie.Insert(first);
        trie.Insert(second);
        trie.Insert(third);

        // Act
        List<Resource> results = trie.Search("Comp");

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => r.Id == "PC-01");
        Assert.Contains(results, r => r.Id == "PC-02");
    }
    [Fact]
    public void Search_DifferentCapitalization_ReturnsResource()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        trie.Insert(resource);

        // Act
        List<Resource> results = trie.Search("computer");

        // Assert
        Assert.Single(results);
        Assert.Equal("PC-01", results[0].Id);
    }
    [Fact]
    public void Search_NonExistingPrefix_ReturnsEmptyList()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        Resource resource = new Resource(
            "PC-01",
            "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available,
            "Library"
        );

        trie.Insert(resource);

        // Act
        List<Resource> results = trie.Search("Projector");

        // Assert
        Assert.Empty(results);
    }
    [Fact]
    public void Search_InvalidPrefix_ReturnsEmptyList()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        // Act & Assert
        Assert.Empty(trie.Search(null));
        Assert.Empty(trie.Search(""));
        Assert.Empty(trie.Search("   "));
    }
    [Fact]
    public void Search_SameName_ReturnsAllResources()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        Resource first = new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available, "Library");

        Resource second = new Resource(
            "PC-02", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Occupied, "CS Department");

        trie.Insert(first);
        trie.Insert(second);

        // Act
        List<Resource> results = trie.Search("Computer 1");

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => r.Id == "PC-01");
        Assert.Contains(results, r => r.Id == "PC-02");
    }
    [Fact]
    public void Search_ExactPrefix_ReturnsOnlyMatchingBranchResources()
    {
        // Arrange
        ResourceTrie trie = new ResourceTrie();

        trie.Insert(new Resource(
            "PC-01", "Computer 1",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"));

        trie.Insert(new Resource(
            "PC-10", "Computer 10",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"));

        trie.Insert(new Resource(
            "PC-11", "Computer 11",
            ResourceType.Computer,
            ResourceStatus.Available, "Library"));

        // Act
        List<Resource> results = trie.Search("Computer 1");

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Contains(results, r => r.Id == "PC-01");
        Assert.Contains(results, r => r.Id == "PC-10");
        Assert.Contains(results, r => r.Id == "PC-11");
    }
}
