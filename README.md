Markdown

# 🌿 LocalWanderer — Hyper-Local Tourist Destination & Itinerary Planner

**LocalWanderer** is an end-to-end full-stack web application designed to bridge the digital divide in hyper-local regional tourism. Centered around **Pallebedda Town Center (6.5367° N, 80.6972° E)**, the system curates 10 regional destinations within a 25 km radius and automates optimal 1-day travel itineraries using the **Haversine Formula**.

> **Academic Context:** Developed as an individual software engineering project for **ITE 2953 – Programming Group Project**, Bachelor of Information Technology (BIT), University of Moratuwa.

---

## ✨ Key Features

* **🗺️ Interactive Topographic Map:** Powered by **Leaflet.js** and **ESRI World Topo** raster tiles with custom markers for Pallebedda town center and regional attractions.
* **🧭 Automated 1-Day Route Optimization:** Uses the **Haversine great-circle distance formula** and a Nearest-Neighbor sorting algorithm on the C# backend to prevent backtracking and calculate cumulative travel distance (in km).
* **⚠️ Contextual Safety & Dress Code Badges:** Displays river safety warnings, slippery rock cautions, and mandatory sacred temple attire rules missing from mainstream mapping platforms.
* **🖼️ 3-Image Interactive Gallery:** Each destination card features three clickable local thumbnails that dynamically update the main preview image.
* **🔍 Category Filtering:** Instant client-side filtering across categories (*Natural*, *Heritage & Religious*, *Adventure*).
* **⚙️ Dynamic Admin Panel (CRUD):** Allows administrators to add new destinations and delete existing records asynchronously via REST APIs without page reloads.

---

## 🛠️ Technology Stack

| Layer | Technologies |
| :--- | :--- |
| **Frontend** | HTML5, CSS3, JavaScript (ES6+), Leaflet.js, ESRI World Topo Map Tiles |
| **Backend API** | C#, ASP.NET Core 8.0 Web API, Entity Framework Core (Code-First) |
| **Database** | SQLite (with relational Foreign Key mapping via `CategoryId`) |
| **Routing Engine** | Custom C# Haversine Distance & Nearest-Neighbor Path Solver |
| **System Modeling** | StarUML / PlantUML (Use Case, Activity, Sequence, Class, ER Diagrams) |

---

## 📂 Project Structure

```text
LocalWanderer/
├── LocalWandererApi/          # C# ASP.NET Core 8.0 Web API Backend
│   ├── Controllers/           # PlacesController & ItineraryController
│   ├── Data/                  # AppDbContext & SQLite Database (.db)
│   ├── Models/                # TouristPlace, Category, DTOs
│   └── Program.cs             # API configuration, CORS & Swagger setup
├── LocalWandererFrontend/     # Vanilla JS & Leaflet.js Frontend
│   ├── images/                # Local high-resolution destination assets
│   ├── index.html             # Main UI & Admin Modal structure
│   ├── style.css              # Responsive styling & safety badges
│   └── app.js                 # Map initialization, Fetch API & UI logic
└── README.md                  # Project documentation

🚀 How to Run Locally
Prerequisites

    .NET 8.0 SDK

    VS Code with Live Server extension (or any local HTTP server)

1. Start the Backend API

    Navigate to the backend project folder containing Program.cs:
    Bash

    cd LocalWandererApi/LocalWandererApi

    Restore dependencies and run the API:
    Bash

    dotnet restore
    dotnet run

    Note the local HTTP port printed in the terminal (e.g., http://localhost:5194).

2. Start the Frontend

    Open LocalWandererFrontend/app.js and ensure API_BASE_URL matches your running backend port:
    JavaScript

    const API_BASE_URL = "http://localhost:5194/api";

    Open LocalWandererFrontend/index.html in VS Code and click "Go Live" (Live Server) to launch the application in your browser.

👨‍💻 Author

Wickramarathna G.W.N.N. (E2410027)

Bachelor of Information Technology (BIT) — University of Moratuwa

100% Individual Contribution: Requirements Engineering (SRS), StarUML System Modeling, C# REST API Development, SQLite Database Design, Leaflet.js Integration, and System Testing.