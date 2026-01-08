# Razor Host Check App

A simple host reachability checker built with ASP.NET Core Razor Pages. This web application allows users to test connectivity and measure response times to any web host or URL using HTTP requests.

## Features

- **Easy to Use Interface**: Simple web form with text input for URLs and hostnames
- **Real-time Results**: Instant feedback on host reachability and HTTP response times
- **Azure Compatible**: Uses HttpClient instead of ICMP ping for cloud compatibility
- **Service-based Architecture**: Uses dependency injection with a dedicated reachability service
- **Bootstrap UI**: Responsive and modern user interface
- **Error Handling**: Comprehensive error handling and user feedback

## Technology Stack

- **ASP.NET Core 10.0**: Web framework
- **Razor Pages**: Server-side rendered pages
- **HttpClient**: For HTTP-based reachability checks
- **Bootstrap 5**: CSS framework for responsive design
- **Dependency Injection**: Clean architecture with injected services

## Key Changes for Azure Compatibility

This application uses **HttpClient** instead of the traditional `System.Net.NetworkInformation.Ping` class because:

- ICMP ping is often restricted in cloud environments like Azure App Service
- HTTP-based checks work reliably across different hosting platforms
- Provides additional information like HTTP status codes
- Better suited for checking web service availability

## Getting Started

### Prerequisites

- .NET 10.0 SDK or later
- Visual Studio Code or Visual Studio

### Installation

1. Clone or download the repository
2. Open the project folder in your preferred IDE
3. Restore dependencies:
   ```bash
   dotnet restore
   ```

### Running the Application

1. Build the project:
   ```bash
   dotnet build
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Open your browser and navigate to the URL shown in the terminal (typically `http://localhost:5144`)

## Usage

1. Navigate to the "Host Check" page from the main navigation
2. Enter a URL or hostname in the text field
   - Examples: `google.com`, `https://microsoft.com`, `http://example.com`, `api.github.com`
3. Click the "Check Reachability" button
4. View the results, including:
   - Success/failure status
   - HTTP status code (if successful)
   - Response time in milliseconds
   - Error messages (if failed)

## Project Structure

```
RazorPingApp/
├── Pages/
│   ├── Index.cshtml              # Home page
│   ├── Index.cshtml.cs           # Home page model
│   ├── Ping.cshtml               # Ping tool page
│   ├── Ping.cshtml.cs            # Ping tool page model
│   ├── Privacy.cshtml            # Privacy page
│   ├── Privacy.cshtml.cs         # Privacy page model
│   ├── Error.cshtml              # Error page
│   ├── Error.cshtml.cs           # Error page model
│   └── Shared/
│       └── _Layout.cshtml        # Shared layout
├── Services/
│   ├── IPingService.cs           # Ping service interface
│   └── PingService.cs            # Ping service implementation
├── wwwroot/                      # Static files (CSS, JS, images)
├── Program.cs                    # Application entry point
├── appsettings.json              # Configuration
└── RazorPingApp.csproj          # Project file
```

## Architecture

The application follows a clean architecture pattern:

- **Presentation Layer**: Razor Pages for UI
- **Service Layer**: `IPingService` interface with `PingService` implementation
- **Dependency Injection**: Services registered in `Program.cs`

### Ping Service

The `PingService` class provides:
- Asynchronous ping operations
- Error handling and logging
- Configurable timeout (5 seconds)
- Detailed result information

## Contributing

Feel free to submit issues and enhancement requests!

## License

This project is open source and available under the [MIT License](LICENSE).
