using Microsoft.AspNetCore.Mvc;
using CampusFlow.Core;

namespace CampusFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NavigationController : ControllerBase
    //It provides API features such as returning JSON, status codes, and HTTP responses without the additional view-rendering functionality.
    {
        private readonly Graph _graph;


        public NavigationController(Graph graph)
        {
            _graph = graph;
        }
        //View() is used to return an HTML view. Our navigation API will return data (JSON),
        //public IActionResult Index()
        //{
        //    return View();

        //}
        //Defines the GET endpoint
        [HttpGet("shortest-path")]
        public ActionResult<PathResult> GetShortestPath(
    string start,
    string end)
        //Receives the two locations from the URL
        {                      //Runs Dijkstra algorithm
            //PathResult result = _graph.FindShortestPath(start, end);
            ////Returns HTTP 200 with the result as JSON
            //return Ok(result);
            PathResult result = _graph.FindShortestPath(start, end);

            if (!result.Found)
            {
                return NotFound(new
                {
                    message = "No route found. Please check your locations or available connections."
                });
            }

            return Ok(result);
        }
        //request will look like this /api/navigation/shortest-path?start=Library&end=VC%20Office

        [HttpPut("block-connection")]
        //PUT because we're updating the status of an existing connection.
        public IActionResult BlockConnection(
            string source,
            string destination,
            bool isBlocked)
        {
            bool result = _graph.SetBlocked(source, destination, isBlocked);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Connection not found."
                });
            }

            return Ok(new
            {
                message = isBlocked
                    ? "Connection blocked successfully."
                    : "Connection unblocked successfully."
            });
        }

    }

}
