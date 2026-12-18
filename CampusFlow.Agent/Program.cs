using CampusFlow.Core;
using CampusFlow.Core.Bookings;

/*
Graph testGraph = new Graph();

testGraph.AddVertex("Library");
testGraph.AddVertex("Computer Lab");

Console.WriteLine(
    testGraph.AddEdge(" Library ", " Computer Lab ", 80)
);
Console.WriteLine(
    testGraph.SetBlocked(" Library ", " Computer Lab ", true)
);
testGraph.DisplayGraph();
*/
//graph.DisplayGraph();

CampusMapData mapData = new CampusMapData();
Graph graph = mapData.CreateMap();

graph.DisplayGraph();

