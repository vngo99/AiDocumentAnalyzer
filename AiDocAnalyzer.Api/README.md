AI Document Analyzer Backend (.NET 8 + JWT Auth + Azure Document Intelligence)

This is the .NET 8 Web API backend for the AI Document Analyzer project.
It provides JWT authentication, document upload, and AI-powered document analysis via Azure Document Intelligence.

Features

User Authentication
JWT-based login & registration
Secure password hashing
Document Upload & Storage
Upload PDFs, images, and office docs
Store metadata in a database (SQLite by default)
AI Document Analysis
Integrates with Azure Document Intelligence (Form Recognizer)
Extracts structured data from uploaded documents
REST API
Auth endpoints (/api/auth)
Document endpoints (/api/documents)
Analysis endpoints (/api/analysis)
CORS Enabled
Allows requests from Angular client

Tech Stack
.NET 8 Web API
Entity Framework Core (SQLite, configurable for SQL Server/Postgres)
JWT Authentication
Azure.AI.DocumentIntelligence SDK
Dependency Injection & Scoped Services

Project Structure
AiDocAnalyzer.Backend/
│── Controllers/
│   ├── AuthController.cs      # Login / Register
│   ├── DocumentsController.cs # Upload / Fetch documents
│   ├── AnalysisController.cs  # Trigger AI analysis
│
│── Models/
│   ├── User.cs
│   ├── Document.cs
│   ├── AnalyzeResult.cs
│
│── Services/
│   ├── AuthService.cs
│   ├── DocumentService.cs
│   ├── AnalysisService.cs
│
│── Data/
│   ├── AppDbContext.cs
│
│── Program.cs                 # Startup, DI, JWT config
│── appsettings.json           # DB + Azure config


API Endpoints
Auth
POST /api/auth/register → Register user
POST /api/auth/login → Login, returns JWT

Documents
POST /api/documents/upload → Upload file (multipart/form-data)
GET /api/documents/{id} → Get document metadata

Analysis
POST /api/analysis/run → Run AI analysis on uploaded doc
GET /api/analysis/{docId} → Get analysis result

License
MIT License © 2025 — AI Document Analyzer