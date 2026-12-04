const params = new URLSearchParams(window.location.search);

const start = params.get("from");
const end = params.get("to");
document.getElementById("start-location").textContent = start;
document.getElementById("end-location").textContent = end;

console.log("Starting location:", start);
console.log("Destination:", end);
// Create the map
const map = L.map("map").setView([31.579, 74.357], 16);

// Add OpenStreetMap tiles
L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
}).addTo(map);
async function getShortestPath() {

    const response = await fetch(
        `/api/Navigation/shortest-path?start=${encodeURIComponent(start)}&end=${encodeURIComponent(end)}`
    );

    const result = await response.json();

    const distanceInKm = (result.totalDistance / 1000).toFixed(2);

    document.getElementById("route-distance").textContent =
        "Total Distance: " + distanceInKm + " km";

    console.log("Shortest path result:", result);

    const routeCoordinates = result.path.map(location => {

        if (!COORDINATES[location]) {
            console.log("Missing coordinates for:", location);
            return null;
        }

        return COORDINATES[location];
    });

    console.log("Route coordinates:", routeCoordinates);

    const validCoordinates = routeCoordinates.filter(
        coordinates => coordinates !== null
    );

    L.polyline(validCoordinates, {
        color: "blue",
        weight: 5
    }).addTo(map);

    const routeLine = L.polyline(validCoordinates, {
        color: "blue",
        weight: 5
    }).addTo(map);

    // Starting location marker
    L.circleMarker(validCoordinates[0], {
        radius: 9,
        color: "green",
        fillColor: "green",
        fillOpacity: 1
    })
        .bindPopup("Start: " + start)
        .addTo(map);

    // Destination marker
    L.circleMarker(validCoordinates[validCoordinates.length - 1], {
        radius: 9,
        color: "red",
        fillColor: "red",
        fillOpacity: 1
    })
        .bindPopup("Destination: " + end)
        .addTo(map);

    map.fitBounds(routeLine.getBounds(), {
        padding: [40, 40]
    });
}

// Call the function ONCE, outside its definition
getShortestPath();


    // Add a test marker
    // Display all campus locations on the map
    Object.entries(COORDINATES).forEach(([name, coordinates]) => {

        const marker = L.marker(coordinates).addTo(map);

        marker.bindPopup(name);

    });


    // Show coordinates when the map is clicked
    map.on("click", function (event) {

        const latitude = event.latlng.lat;
        const longitude = event.latlng.lng;

        L.popup()
            .setLatLng(event.latlng)
            .setContent(
                "Latitude: " + latitude.toFixed(6) +
                "<br>Longitude: " + longitude.toFixed(6)
            )
            .openOn(map);
    });
document.getElementById("block-button").addEventListener("click", async function () {

    const source = document.getElementById("block-source").value;
    const destination = document.getElementById("block-destination").value;

    const response = await fetch(
        `/api/Navigation/block-connection?source=${encodeURIComponent(source)}&destination=${encodeURIComponent(destination)}&isBlocked=true`,
        {
            method: "PUT"
        }
    );

    const result = await response.json();

    document.getElementById("block-message").textContent = result.message;
});
