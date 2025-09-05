AI Document Analyzer (Full Stack)

An end-to-end AI-powered document analysis system built with:
.NET 8 Web API backend (JWT Auth + Azure Document Intelligence)
Blazor WebAssembly frontend (Razor components + JWT login/register)

This project allows users to register/login, upload documents, and run AI-powered analysis (OCR, sentiment, entity extraction, key phrases) using Azure Document Intelligence + Text Analytics.

Features

Authentication
JWT-based login & register
Secure password hashing

Document Management
Upload PDFs/images
Store metadata in SQLite (configurable for SQL Server/Postgres)

AI-Powered Analysis
OCR with Azure Document Intelligence
Extract text, sentiment, key phrases, and entities

Frontend (Blazor WebAssembly)
Login, Register, and Analyze pages
Calls backend API with JWT
Displays AI analysis results

Tech Stack

Backend
.NET 8 Web API
Entity Framework Core (SQLite)
JWT Authentication
Azure.AI.DocumentIntelligence
Azure.AI.TextAnalytics

Frontend
Blazor WebAssembly (Razor)
HttpClient + DI
Tailwind CSS (optional styling)
JWT Token Provider for Auth

Project Structure
ai-doc-analyzer/
│── backend/                   # .NET 8 Web API
│   ├── Controllers/           # Auth, Documents, Analysis
│   ├── Models/                # User, Document, AnalysisRun
│   ├── Services/              # Auth + AI logic
│   ├── Data/                  # EF Core DbContext
│   ├── Program.cs
│   ├── appsettings.json
│
│── frontend/                  # Blazor WebAssembly client
│   ├── Pages/                 # Login, Register, Analyze
│   ├── Services/              # JwtTokenProvider
│   ├── wwwroot/               # CSS, Tailwind
│   ├── Program.cs
│   ├── App.razor
│
│── README.md                  # (this file)


License
MIT License © 2025 — AI Document Analyzer