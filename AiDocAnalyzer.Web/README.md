AI Document Analyzer Frontend (Blazor WebAssembly + JWT Auth)

This is the Blazor WebAssembly frontend for the AI Document Analyzer project.
It provides a minimal UI for user authentication, document upload, and AI-powered analysis.

The frontend consumes the .NET 8 Web API backend
Features

JWT Authentication
Login & Register pages
JWT stored in local storage
Authenticated requests to backend
Document Upload
Upload PDF/images for analysis
AI Analysis
Send documents to backend
View extracted text, sentiment, and entities
Blazor Components

Login.razor
Register.razor
Analyze.razor

Tech Stack
Blazor WebAssembly (Razor Components)
.NET 8
HttpClient with JWT injection
Entity Framework Core (via backend)
Tailwind CSS (optional)

Project Structure
AiDocAnalyzer.Client/
│── Pages/
│   ├── Login.razor       # Login page
│   ├── Register.razor    # Registration page
│   ├── Analyze.razor     # Upload + AI analysis
│
│── Services/
│   ├── JwtTokenProvider.cs  # Stores/retrieves JWT
│
│── wwwroot/
│   ├── css/
│   │   └── app.css       # Custom/Tailwind styles
│
│── Program.cs            # HttpClient + DI setup
│── App.razor             # Router
│── MainLayout.razor      # Layout shell


Pages
Login (/login)
User enters username/password
Retrieves JWT from backend
Saves JWT to JwtTokenProvider

Register (/register)
New user registration
Password confirmation
Redirects to login on success

Analyze (/analyze)
Uploads document to backend
Calls AI analysis
Displays:
Extracted text
Sentiment score
Key phrases
Entities

License
MIT License © 2025 — AI Document Analyzer