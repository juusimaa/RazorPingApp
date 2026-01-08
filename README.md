# Razor Ping App

A simple network ping utility built with ASP.NET Core Razor Pages. This web application allows users to test network connectivity and measure response times to any host or IP address.

## Features

- **Easy to Use Interface**: Simple web form with text input for addresses
- **Real-time Results**: Instant feedback on network connectivity and response times
- **Service-based Architecture**: Uses dependency injection with a dedicated ping service
- **Bootstrap UI**: Responsive and modern user interface
- **Error Handling**: Comprehensive error handling and user feedback

## Technology Stack

- **ASP.NET Core 10.0**: Web framework
- **Razor Pages**: Server-side rendered pages
- **C# Ping Service**: Uses `System.Net.NetworkInformation.Ping`
- **Bootstrap 5**: CSS framework for responsive design
- **Dependency Injection**: Clean architecture with injected services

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

1. Navigate to the "Ping Tool" page from the main navigation
2. Enter an IP address or hostname in the text field
   - Examples: `google.com`, `8.8.8.8`, `microsoft.com`, `1.1.1.1`
3. Click the "Ping" button
4. View the results, including:
   - Success/failure status
   - Response time in milliseconds (if successful)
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
