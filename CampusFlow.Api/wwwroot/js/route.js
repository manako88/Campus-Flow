const params = new URLSearchParams(window.location.search);

const start = params.get("from");
const end = params.get("to");
document.getElementById("start-location").textContent = start;
document.getElementById("end-location").textContent = end;

console.log("Starting location:", start);
console.log("Destination:", end);
// Create the map and set its initial location to UET Lahore
const map = L.map("map").setView([31.579, 74.357], 16);

// Add OpenStreetMap tiles
L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
}).addTo(map);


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
