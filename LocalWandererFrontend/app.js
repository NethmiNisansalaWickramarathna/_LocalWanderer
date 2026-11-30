const API_BASE_URL = 'https://localhost:7058/api';

// Pallebedda Center Coordinates
const PALLEBEDDA_COORDS = [6.5367, 80.6972];

let map;
let markers = [];
let allPlaces = [];
let selectedPlaceIds = [];

// DOM Elements
const placesList = document.getElementById('placesList');
const planCountSpan = document.getElementById('planCount');
const viewPlanBtn = document.getElementById('viewPlanBtn');
const itineraryModal = document.getElementById('itineraryModal');
const closeModal = document.getElementById('closeModal');
const itineraryResults = document.getElementById('itineraryResults');
const itinerarySummary = document.getElementById('itinerarySummary');
const totalDistanceSpan = document.getElementById('totalDistance');
const routeMessage = document.getElementById('routeMessage');
const filterButtons = document.querySelectorAll('.filter-btn');

// Initialize Map & Fetch Data on Load
document.addEventListener('DOMContentLoaded', () => {
    initMap();
    fetchPlaces();
    setupEventListeners();
});

// 1. Initialize Leaflet Map
function initMap() {
    map = L.map('map').setView(PALLEBEDDA_COORDS, 11);

    // ESRI World Topo Map (No API Key Required & Never Blocked)
    L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Topo_Map/MapServer/tile/{z}/{y}/{x}', {
        maxZoom: 18,
        attribution: 'Tiles &copy; Esri &mdash; Esri, DeLorme, NAVTEQ, TomTom, Intermap, iPC, USGS, FAO, NPS, NRCAN, GeoBase, Kadaster NL, Ordnance Survey, Esri Japan, METI, Esri China (Hong Kong), and the GIS User Community'
    }).addTo(map);

    // Marker for Pallebedda Center
    L.circleMarker(PALLEBEDDA_COORDS, {
        color: '#1b4332',
        fillColor: '#2d6a4f',
        fillOpacity: 0.9,
        radius: 8
    }).addTo(map).bindPopup('<strong>Pallebedda Town Center</strong><br>Starting Point');
}

// 2. Fetch Places from C# Backend API
async function fetchPlaces(categoryId = 0) {
    try {
        let url = `${API_BASE_URL}/places`;
        if (categoryId > 0) {
            url += `?categoryId=${categoryId}`;
        }

        const response = await fetch(url);
        if (!response.ok) throw new Error('Failed to fetch places');

        const places = await response.json();
        if (categoryId === 0) {
            allPlaces = places;
        }

        renderPlacesUI(places);
        renderMapMarkers(places);
    } catch (error) {
        console.error('Error fetching data:', error);
        placesList.innerHTML = `<p style="color:red; padding:10px;">Cannot connect to Backend API. Make sure Visual Studio API is running!</p>`;
    }
}

// 3. Render Cards in Sidebar with 3-Image Gallery & Delete Button
function renderPlacesUI(places) {
    placesList.innerHTML = '';

    places.forEach(place => {
        const isSelected = selectedPlaceIds.includes(place.placeId);
        const card = document.createElement('div');
        card.className = 'place-card';
        card.innerHTML = `
            <div class="image-gallery">
                <img id="main-img-${place.placeId}" src="${place.imageUrl}" class="card-main-img" alt="${place.name}">
                <div class="gallery-thumbs">
                    <img src="${place.imageUrl}" onclick="changeThumb(${place.placeId}, '${place.imageUrl}')" class="thumb" alt="thumb1">
                    ${place.imageUrl2 ? `<img src="${place.imageUrl2}" onclick="changeThumb(${place.placeId}, '${place.imageUrl2}')" class="thumb" alt="thumb2">` : ''}
                    ${place.imageUrl3 ? `<img src="${place.imageUrl3}" onclick="changeThumb(${place.placeId}, '${place.imageUrl3}')" class="thumb" alt="thumb3">` : ''}
                </div>
            </div>
            <div class="place-card-content">
                <div class="place-header">
                    <span class="place-title">${place.name}</span>
                    <span class="badge badge-${place.categoryId}">Cat ${place.categoryId}</span>
                </div>
                <p class="place-desc">${place.description}</p>
                <div class="place-meta">
                    <strong>Distance:</strong> ${place.distanceKm} km from Pallebedda<br>
                    <strong>Hours:</strong> ${place.openingHours}
                </div>
                ${place.safetyTips ? `<div class="safety-note">⚠️ ${place.safetyTips}</div>` : ''}
                ${place.dressCode ? `<div class="safety-note" style="background:#e8f4fd; color:#0c5460;">👔 ${place.dressCode}</div>` : ''}
                <div class="card-actions" style="display:flex; gap:8px;">
                    <button class="btn-add ${isSelected ? 'selected' : ''}" onclick="togglePlaceSelection(${place.placeId})" style="flex:1;">
                        ${isSelected ? '✓ In Your Plan' : '+ Add to Day Plan'}
                    </button>
                    <button class="btn-delete" onclick="deletePlace(${place.placeId}, '${place.name}')" title="Delete Destination" style="background:#dc3545; color:white; border:none; padding:8px 12px; border-radius:4px; cursor:pointer;">
                        🗑️
                    </button>
                </div>
            </div>
        `;
        placesList.appendChild(card);
    });
}

// Function to switch main image via thumbnails
window.changeThumb = function(placeId, newSrc) {
    const imgEl = document.getElementById(`main-img-${placeId}`);
    if (imgEl) {
        imgEl.src = newSrc;
    }
};

// 4. Render Markers on Leaflet Map
function renderMapMarkers(places) {
    // Clear existing markers
    markers.forEach(m => map.removeLayer(m));
    markers = [];

    places.forEach(place => {
        const marker = L.marker([place.latitude, place.longitude]).addTo(map);
        
        marker.bindPopup(`
            <div style="max-width:200px;">
                <strong>${place.name}</strong><br>
                <span>${place.distanceKm} km from Pallebedda</span><br>
                <button onclick="togglePlaceSelection(${place.placeId})" style="margin-top:6px; padding:4px 8px; cursor:pointer;">
                    ${selectedPlaceIds.includes(place.placeId) ? 'Remove from Plan' : 'Add to Plan'}
                </button>
            </div>
        `);

        markers.push(marker);
    });
}

// 5. Add / Remove from Day Plan
window.togglePlaceSelection = function(placeId) {
    if (selectedPlaceIds.includes(placeId)) {
        selectedPlaceIds = selectedPlaceIds.filter(id => id !== placeId);
    } else {
        selectedPlaceIds.push(placeId);
    }

    planCountSpan.innerText = selectedPlaceIds.length;
    
    // Refresh current cards and popups to update button text
    const activeCategoryBtn = document.querySelector('.filter-btn.active');
    const activeCategory = activeCategoryBtn ? activeCategoryBtn.dataset.category : 0;
    fetchPlaces(parseInt(activeCategory));
};

// 6. Delete Destination via Backend API
window.deletePlace = async function(placeId, placeName) {
    if (confirm(`Are you sure you want to delete "${placeName}"?`)) {
        try {
            const res = await fetch(`${API_BASE_URL}/places/${placeId}`, {
                method: 'DELETE'
            });

            if (res.ok) {
                alert('Destination deleted successfully!');
                // Remove from selected list if present
                selectedPlaceIds = selectedPlaceIds.filter(id => id !== placeId);
                planCountSpan.innerText = selectedPlaceIds.length;
                // Refresh place list & map pins
                fetchPlaces();
            } else {
                alert('Error deleting destination.');
            }
        } catch (err) {
            console.error(err);
            alert('Server connection error.');
        }
    }
};

// 7. Setup Event Listeners
function setupEventListeners() {
    // Category Filter Buttons
    filterButtons.forEach(btn => {
        btn.addEventListener('click', () => {
            filterButtons.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            fetchPlaces(parseInt(btn.dataset.category));
        });
    });

    // View Plan Button (Open Modal & Call Itinerary API)
    viewPlanBtn.addEventListener('click', async () => {
        itineraryModal.style.display = 'block';

        if (selectedPlaceIds.length === 0) {
            itineraryResults.innerHTML = '<p>Please select at least one attraction to generate your day itinerary.</p>';
            itinerarySummary.style.display = 'none';
            return;
        }

        try {
            itineraryResults.innerHTML = '<p>Calculating optimal route from Pallebedda...</p>';
            
            const response = await fetch(`${API_BASE_URL}/itinerary/plan`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ placeIds: selectedPlaceIds })
            });

            const data = await response.json();

            if (response.ok) {
                let html = '';
                data.orderedPlaces.forEach((p, idx) => {
                    html += `
                        <div class="itinerary-step">
                            <strong>Stop ${idx + 1}: ${p.name}</strong> (${p.distanceKm} km away)<br>
                            <small>${p.description}</small>
                        </div>
                    `;
                });
                itineraryResults.innerHTML = html;
                totalDistanceSpan.innerText = data.totalDistanceKm;
                routeMessage.innerText = data.message;
                itinerarySummary.style.display = 'block';
            } else {
                itineraryResults.innerHTML = `<p style="color:red;">${data.message}</p>`;
            }
        } catch (error) {
            itineraryResults.innerHTML = '<p style="color:red;">Error calculating route plan.</p>';
        }
    });

    // Close Modal
    closeModal.addEventListener('click', () => {
        itineraryModal.style.display = 'none';
    });

    window.addEventListener('click', (e) => {
        if (e.target === itineraryModal) {
            itineraryModal.style.display = 'none';
        }
    });
}

// Admin Controls
const adminToggleBtn = document.getElementById('adminToggleBtn');
const adminModal = document.getElementById('adminModal');
const closeAdminModal = document.getElementById('closeAdminModal');
const addPlaceForm = document.getElementById('addPlaceForm');

if (adminToggleBtn) {
    adminToggleBtn.addEventListener('click', () => {
        adminModal.style.display = 'block';
    });

    closeAdminModal.addEventListener('click', () => {
        adminModal.style.display = 'none';
    });

    addPlaceForm.addEventListener('submit', async (e) => {
        e.preventDefault();

        const newPlace = {
            name: document.getElementById('pName').value,
            categoryId: parseInt(document.getElementById('pCategory').value),
            description: document.getElementById('pDesc').value,
            distanceKm: parseFloat(document.getElementById('pDist').value),
            openingHours: document.getElementById('pHours').value,
            latitude: parseFloat(document.getElementById('pLat').value),
            longitude: parseFloat(document.getElementById('pLon').value),
            imageUrl: document.getElementById('pImg').value.trim() || 'images/place1_1.jpg'
        };

        try {
            const res = await fetch(`${API_BASE_URL}/places`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(newPlace)
            });

            if (res.ok) {
                alert('New destination successfully added to database!');
                addPlaceForm.reset();
                adminModal.style.display = 'none';
                fetchPlaces(); // Refresh list and map
            } else {
                alert('Error adding destination.');
            }
        } catch (err) {
            console.error(err);
            alert('Server connection error.');
        }
    });
}