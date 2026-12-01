using CampusFlow.Core;
using Xunit;

namespace CampusFlow.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void AddVertex_ValidName_ReturnsTrue()
        {
            // Arrange
            Graph graph = new Graph();

            // Act
            bool result = graph.AddVertex("Library");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void AddVertex_DuplicateName_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");

            // Act
            bool result = graph.AddVertex("Library");

            // Assert
            Assert.False(result);
        }
        [Fact]
        public void AddVertex_InvalidName_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();

            // Act & Assert
            Assert.False(graph.AddVertex(null));
            Assert.False(graph.AddVertex(""));
            Assert.False(graph.AddVertex("   "));
        }
        [Fact]
        public void AddEdge_ValidConnection_ReturnsTrue()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");

            // Act
            bool result = graph.AddEdge("Library", "Computer Lab", 80);

            // Assert
            Assert.True(result);
        }
        [Fact]
        public void AddEdge_DuplicateConnection_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");

            graph.AddEdge("Library", "Computer Lab", 80);

            // Act
            bool result = graph.AddEdge("Library", "Computer Lab", 80);

            // Assert
            Assert.False(result);
        }
        [Fact]
        public void AddEdge_NonExistingVertex_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");

            // Act
            bool result = graph.AddEdge("Library", "Cafeteria", 100);

            // Assert
            Assert.False(result);
        }
        [Fact]
        public void AddEdge_InvalidDistance_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");

            // Act & Assert
            Assert.False(graph.AddEdge("Library", "Computer Lab", 0));
            Assert.False(graph.AddEdge("Library", "Computer Lab", -20));
        }
        [Fact]
        public void AddEdge_SelfConnection_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");

            // Act
            bool result = graph.AddEdge("Library", "Library", 50);

            // Assert
            Assert.False(result);
        }
        [Fact]
        public void SetBlocked_ValidConnection_ReturnsTrue()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            // Act
            bool blockResult = graph.SetBlocked(
                "Library", "Computer Lab", true);

            bool unblockResult = graph.SetBlocked(
                "Library", "Computer Lab", false);

            // Assert
            Assert.True(blockResult);
            Assert.True(unblockResult);
        }
        [Fact]
        public void SetBlocked_NonExistingConnection_ReturnsFalse()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Cafeteria");

            // Act
            bool result = graph.SetBlocked(
                "Library", "Cafeteria", true);

            // Assert
            Assert.False(result);
        }
        [Fact]
        public void GetNeighbours_ExistingLocation_ReturnsConnections()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddVertex("Cafeteria");

            graph.AddEdge("Library", "Computer Lab", 80);
            graph.AddEdge("Library", "Cafeteria", 120);

            // Act
            List<Edge> neighbours = graph.GetNeighbours("Library");

            // Assert
            Assert.Equal(2, neighbours.Count);
        }
        [Fact]
        public void GetNeighbours_NonExistingLocation_ReturnsEmptyList()
        {
            // Arrange
            Graph graph = new Graph();

            // Act
            List<Edge> neighbours = graph.GetNeighbours("Medical Centre");

            // Assert
            Assert.Empty(neighbours);
        }
        [Fact]
        public void SetBlocked_UpdatesBothDirections()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            // Act
            graph.SetBlocked("Library", "Computer Lab", true);

            // Assert
            var forward = graph.GetNeighbours("Library");
            var reverse = graph.GetNeighbours("Computer Lab");

            Assert.True(forward[0].IsBlocked);
            Assert.True(reverse[0].IsBlocked);
        }
        [Fact]
        public void SetBlocked_UnblocksBothDirections()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            graph.SetBlocked("Library", "Computer Lab", true);

            // Act
            graph.SetBlocked("Library", "Computer Lab", false);

            // Assert
            var forward = graph.GetNeighbours("Library");
            var reverse = graph.GetNeighbours("Computer Lab");

            Assert.False(forward[0].IsBlocked);
            Assert.False(reverse[0].IsBlocked);
        }
        [Fact]
        public void GetNeighbours_InvalidLocation_ReturnsEmptyList()
        {
            // Arrange
            Graph graph = new Graph();

            // Act & Assert
            Assert.Empty(graph.GetNeighbours(""));
            Assert.Empty(graph.GetNeighbours("   "));
        }
        [Fact]
        public void GetNeighbours_ModifyingReturnedList_DoesNotChangeGraph()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            // Act
            List<Edge> neighbours = graph.GetNeighbours("Library");
            neighbours.Clear();

            // Assert
            Assert.Single(graph.GetNeighbours("Library"));
        }
        [Fact]
        public void GetNeighbours_ModifyingReturnedEdge_DoesNotChangeGraph()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            // Act
            List<Edge> neighbours = graph.GetNeighbours("Library");
            neighbours[0].IsBlocked = true;

            // Assert
            Assert.False(graph.GetNeighbours("Library")[0].IsBlocked);
        }
        [Fact]
        public void SetBlocked_InvalidLocation_ReturnsFalse()
        {
            Graph graph = new Graph();

            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            Assert.False(graph.SetBlocked(null, "Computer Lab", true));
            Assert.False(graph.SetBlocked("", "Computer Lab", true));
            Assert.False(graph.SetBlocked("Library", " ", true));
        }
        [Fact]
        public void AddVertex_DifferentCaseDuplicate_ReturnsFalse()
        {
            Graph graph = new Graph();

            Assert.True(graph.AddVertex("Library"));
            Assert.False(graph.AddVertex("library"));
            Assert.False(graph.AddVertex("LIBRARY"));
        }
        [Fact]
        public void AddEdge_DifferentCaseDuplicate_ReturnsFalse()
        {
            Graph graph = new Graph();

            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");

            Assert.True(graph.AddEdge("Library", "Computer Lab", 80));

            // Same connection, but different capitalization
            Assert.False(graph.AddEdge("library", "computer lab", 80));

            // Reverse connection should also be rejected
            Assert.False(graph.AddEdge("Computer Lab", "Library", 80));
        }
        [Fact]
        public void GetNeighbours_DifferentCaseLocation_ReturnsConnections()
        {
            Graph graph = new Graph();

            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");
            graph.AddEdge("Library", "Computer Lab", 80);

            List<Edge> neighbours = graph.GetNeighbours("library");

            Assert.Single(neighbours);
            Assert.Equal("Computer Lab", neighbours[0].Destination);
        }
        [Fact]
        public void AddEdge_UsesOriginalVertexNames()
        {
            // Arrange
            Graph graph = new Graph();

            graph.AddVertex("Library");
            graph.AddVertex("Computer Lab");

            // Act
            graph.AddEdge("library", "computer lab", 80);

            // Assert
            List<Edge> neighbours = graph.GetNeighbours("Library");

            Assert.Equal("Computer Lab", neighbours[0].Destination);
        }
        [Fact]
        public void AddEdge_DecimalDistance_StoresCorrectly()
        {
            Graph graph = new Graph();

            graph.AddVertex("Main Gate");
            graph.AddVertex("Library");

            graph.AddEdge("Main Gate", "Library", 70.02);

            var neighbours = graph.GetNeighbours("Main Gate");

            Assert.Equal(70.02, neighbours[0].Meters);
        }
        [Fact]
        public void CreateMap_LoadsRealCampusConnection()
        {
            // Arrange
            CampusMapData mapData = new CampusMapData();

            // Act
            Graph graph = mapData.CreateMap();

            // Assert
            var neighbours = graph.GetNeighbours("AED Institute");

            Assert.Contains(neighbours, edge =>
                edge.Destination == "IB&M-UET" &&
                edge.Meters == 104.67);
        }
        [Fact]
        public void CreateMap_ConnectionWorksBothDirections()
        {
            // Arrange
            CampusMapData mapData = new CampusMapData();
            Graph graph = mapData.CreateMap();

            // Act
            var forward = graph.GetNeighbours("AED Institute");
            var reverse = graph.GetNeighbours("IB&M-UET");

            // Assert
            Assert.Contains(forward, edge =>
                edge.Destination == "IB&M-UET" &&
                edge.Meters == 104.67);

            Assert.Contains(reverse, edge =>
                edge.Destination == "AED Institute" &&
                edge.Meters == 104.67);
        }
        [Fact]
        public void FindShortestPath_DirectConnection_ReturnsCorrectDistance()
        {
            // Arrange
            CampusMapData mapData = new CampusMapData();
            Graph graph = mapData.CreateMap();

            // Act
            var neighbours = graph.GetNeighbours("AED Institute");

            // Assert
            Assert.Contains(neighbours, edge =>
                edge.Destination == "IB&M-UET" &&
                edge.Meters == 104.67);
        }
        [Fact]
        public void FindShortestPath_ReturnsShortestRoute()
        {
            // Arrange
            Graph graph = new Graph();

            graph.AddVertex("A");
            graph.AddVertex("B");
            graph.AddVertex("C");

            graph.AddEdge("A", "B", 10);
            graph.AddEdge("B", "C", 20);
            graph.AddEdge("A", "C", 50);

            // Act
            PathResult result = graph.FindShortestPath("A", "C");

            // Assert
            Assert.True(result.Found);
            Assert.Equal(new List<string> { "A", "B", "C" }, result.Path);
            Assert.Equal(30, result.TotalDistance);
        }
        [Fact]
        public void FindShortestPath_IgnoresBlockedEdges()
        {
            // Arrange
            Graph graph = new Graph();

            graph.AddVertex("A");
            graph.AddVertex("B");
            graph.AddVertex("C");

            graph.AddEdge("A", "B", 10);
            graph.AddEdge("B", "C", 20);
            graph.AddEdge("A", "C", 50);

            graph.SetBlocked("B", "C", true);

            // Act
            PathResult result = graph.FindShortestPath("A", "C");

            // Assert
            Assert.True(result.Found);
            Assert.Equal(new List<string> { "A", "C" }, result.Path);
            Assert.Equal(50, result.TotalDistance);
        }
        [Fact]
        public void FindShortestPath_NoRouteExists_ReturnsNotFound()
        {
            // Arrange
            Graph graph = new Graph();

            graph.AddVertex("A");
            graph.AddVertex("B");
            graph.AddVertex("C");

            graph.AddEdge("A", "B", 10);
            // C has no connection to A or B.

            // Act
            PathResult result = graph.FindShortestPath("A", "C");

            // Assert
            Assert.False(result.Found);
            Assert.Empty(result.Path);
        }
        [Fact]
        public void FindShortestPath_PreservesDecimalDistances()
        {
            // Arrange
            Graph graph = new Graph();

            graph.AddVertex("A");
            graph.AddVertex("B");
            graph.AddVertex("C");

            graph.AddEdge("A", "B", 10.5);
            graph.AddEdge("B", "C", 20.25);

            // Act
            PathResult result = graph.FindShortestPath("A", "C");

            // Assert
            Assert.True(result.Found);
            Assert.Equal(30.75, result.TotalDistance);
        }
        [Fact]
        public void FindShortestPath_SameStartAndEnd_ReturnsZeroDistance()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");

            // Act
            PathResult result = graph.FindShortestPath("Library", "Library");

            // Assert
            Assert.True(result.Found);
            Assert.Equal(new List<string> { "Library" }, result.Path);
            Assert.Equal(0, result.TotalDistance);
        }
        [Fact]
        public void FindShortestPath_InvalidLocation_ReturnsNotFound()
        {
            // Arrange
            Graph graph = new Graph();
            graph.AddVertex("Library");

            // Act
            PathResult result = graph.FindShortestPath("Library", "Unknown");

            // Assert
            Assert.False(result.Found);
            Assert.Empty(result.Path);
        }
        [Fact]
        public void FindShortestPath_IgnoresLocationCapitalization()
        {
            // Arrange
            Graph graph = new Graph();

            graph.AddVertex("Library");
            graph.AddVertex("Admin Block");

            graph.AddEdge("Library", "Admin Block", 25.5);

            // Act
            PathResult result = graph.FindShortestPath("library", "ADMIN BLOCK");

            // Assert
            Assert.True(result.Found);
            Assert.Equal(new List<string> { "Library", "Admin Block" }, result.Path);
            Assert.Equal(25.5, result.TotalDistance);
        }
        [Fact]
        public void MinHeap_Insert_StoresSmallestItemAtRoot()
        {
            MinHeap heap = new MinHeap();

            heap.Insert(new HeapItem("Library", 50));
            heap.Insert(new HeapItem("Admin Block", 20));
            heap.Insert(new HeapItem("VC Office", 30));

            HeapItem result = heap.Peek();

            Assert.Equal("Admin Block", result.Location);
            Assert.Equal(20, result.Distance);
        }
        [Fact]
        public void MinHeap_ExtractMin_ReturnsSmallestItem()
        {
            MinHeap heap = new MinHeap();

            heap.Insert(new HeapItem("Library", 50));
            heap.Insert(new HeapItem("Admin Block", 20));
            heap.Insert(new HeapItem("VC Office", 30));

            HeapItem result = heap.ExtractMin();

            Assert.Equal("Admin Block", result.Location);
            Assert.Equal(20, result.Distance);

            // After extraction, 30 should become the new minimum
            Assert.Equal(30, heap.Peek().Distance);
        }
        [Fact]
        public void MinHeap_EmptyHeap_ReturnsNull()
        {
            MinHeap heap = new MinHeap();

            Assert.Null(heap.Peek());
            Assert.Null(heap.ExtractMin());
        }
        [Fact]
        public void MinHeap_ExtractMin_ReturnsItemsInAscendingOrder()
        {
            MinHeap heap = new MinHeap();

            heap.Insert(new HeapItem("Library", 50));
            heap.Insert(new HeapItem("Admin Block", 20));
            heap.Insert(new HeapItem("VC Office", 30));
            heap.Insert(new HeapItem("Sports Auditorium", 10));

            Assert.Equal(10, heap.ExtractMin().Distance);
            Assert.Equal(20, heap.ExtractMin().Distance);
            Assert.Equal(30, heap.ExtractMin().Distance);
            Assert.Equal(50, heap.ExtractMin().Distance);
        }
    }
}