// =====================================================================
// PAGE 1: SEARCH PAGE
// What this file does:
//   1. Fills the list of place names (suggestions while typing)
//   2. Checks the From and To names, then opens the route page
//   3. Lets the user block and unblock connections and places
//      (the blocked list is saved in the browser, so the route page can use it)
// It needs js/data.js to be loaded first (LOCATIONS and CONNECTIONS).
// =====================================================================

const STORAGE_KEY = "campusflow_blocked";   // route.js reads the blocked list with this key

const $ = id => document.getElementById(id);

// ---------- helpers ----------

// Turn what the user typed into the exact place name (or null if there is no such place).
const nameLookup = new Map(LOCATIONS.map(n => [n.toLowerCase(), n]));
function matchPlace(text) {
    return nameLookup.get(text.trim().toLowerCase()) || null;
}

// A connection has no direction, so "A + B" and "B + A" must give the same key.
function edgeKey(a, b) {
    return [a, b].sort().join("|||");
}
const connectionSet = new Set(CONNECTIONS.map(([a, b]) => edgeKey(a, b)));

// Show a message under a form. bad = true shows it in the error colour.
function setMsg(id, text, bad) {
    const el = $(id);
    el.textContent = text;
    el.className = "msg" + (bad ? " bad" : "");
}

// ---------- blocked list (saved in the browser) ----------
// Saved as: { edges: [["Library","Lalazar"], ...], places: ["bus stand", ...] }

function loadBlocked() {
    try {
        const data = JSON.parse(localStorage.getItem(STORAGE_KEY));
        if (data && Array.isArray(data.edges) && Array.isArray(data.places)) return data;
    } catch (e) { /* ignore: start with an empty list */ }
    return { edges: [], places: [] };
}

function saveBlocked() {
    try { localStorage.setItem(STORAGE_KEY, JSON.stringify(blocked)); }
    catch (e) { setMsg("blockMsg", "Could not save the blocked list in this browser.", true); }
}

let blocked = loadBlocked();

function renderBlocked() {
    const list = $("blockedList");
    list.innerHTML = "";

    function addRow(text, onUnblock) {
        const li = document.createElement("li");
        const span = document.createElement("span");
        span.textContent = text;
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "light small";
        btn.textContent = "Unblock";
        btn.addEventListener("click", onUnblock);
        li.append(span, btn);
        list.appendChild(li);
    }

    blocked.edges.forEach(([a, b], i) => {
        addRow("Connection: " + a + " \u2194 " + b, () => {
            blocked.edges.splice(i, 1);
            saveBlocked(); renderBlocked();
            setMsg("blockMsg", "Unblocked: " + a + " \u2194 " + b, false);
        });
    });

    blocked.places.forEach((p, i) => {
        addRow("Place: " + p, () => {
            blocked.places.splice(i, 1);
            saveBlocked(); renderBlocked();
            setMsg("blockMsg", "Unblocked place: " + p, false);
        });
    });

    if (blocked.edges.length === 0 && blocked.places.length === 0) {
        const li = document.createElement("li");
        li.textContent = "Nothing is blocked.";
        li.style.color = "var(--muted)";
        list.appendChild(li);
    }
}

// ---------- 1. fill the suggestion list ----------
const datalist = $("places");
LOCATIONS.forEach(name => {
    const option = document.createElement("option");
    option.value = name;
    datalist.appendChild(option);
});

// ---------- 2. search form ----------
$("searchForm").addEventListener("submit", event => {
    event.preventDefault();                         // do not let the browser send the form itself

    const from = matchPlace($("from").value);
    const to = matchPlace($("to").value);

    if (!from || !to) {
        setMsg("searchMsg", "Please choose both places from the list.", true);
        return;
    }
    if (from === to) {
        setMsg("searchMsg", "Start and end are the same place.", true);
        return;
    }

    setMsg("searchMsg", "", false);
    // Open the route page. It reads the two names from the web address.
    window.location.href =
        "route.html?from=" + encodeURIComponent(from) + "&to=" + encodeURIComponent(to);
});



// ---------- 3. blocked paths ----------
$("blockEdgeForm").addEventListener("submit", event => {
    event.preventDefault();
    const a = matchPlace($("blockA").value);
    const b = matchPlace($("blockB").value);

    if (!a || !b) return setMsg("blockMsg", "Please choose both places from the list.", true);
    if (a === b) return setMsg("blockMsg", "Please choose two different places.", true);
    if (!connectionSet.has(edgeKey(a, b)))
        return setMsg("blockMsg", "These two places are not directly connected.", true);
    if (blocked.edges.some(([x, y]) => edgeKey(x, y) === edgeKey(a, b)))
        return setMsg("blockMsg", "That connection is already blocked.", true);

    blocked.edges.push([a, b]);
    saveBlocked(); renderBlocked();
    setMsg("blockMsg", "Blocked: " + a + " \u2194 " + b, false);
    $("blockA").value = "";
    $("blockB").value = "";
});

$("blockPlaceForm").addEventListener("submit", event => {
    event.preventDefault();
    const p = matchPlace($("blockPlace").value);

    if (!p) return setMsg("blockMsg", "Please choose a place from the list.", true);
    if (blocked.places.includes(p)) return setMsg("blockMsg", "That place is already blocked.", true);

    blocked.places.push(p);
    saveBlocked(); renderBlocked();
    setMsg("blockMsg", "Blocked place: " + p, false);
    $("blockPlace").value = "";
});

$("clearBlockedBtn").addEventListener("click", () => {
    blocked = { edges: [], places: [] };
    saveBlocked(); renderBlocked();
    setMsg("blockMsg", "All blocks removed.", false);
});

// ---------- start ----------
renderBlocked();