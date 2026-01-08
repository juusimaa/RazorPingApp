using System.Diagnostics;

namespace RazorPingApp.Services
{
    public class PingService : IPingService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PingService> _logger;

        public PingService(HttpClient httpClient, ILogger<PingService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<PingResult> CheckReachabilityAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return new PingResult
                {
                    Success = false,
                    Status = "Invalid",
                    ErrorMessage = "Address cannot be empty",
                    Address = address
                };
            }

            try
            {
                // Ensure the address has a protocol
                string url = EnsureValidUrl(address);
                
                _logger.LogInformation("Checking reachability for {Address}", url);

                var stopwatch = Stopwatch.StartNew();
                
                using var response = await _httpClient.GetAsync(url);
                
                stopwatch.Stop();

                var result = new PingResult
                {
                    Address = address,
                    Success = response.IsSuccessStatusCode,
                    Status = response.StatusCode.ToString(),
                    ResponseTime = stopwatch.ElapsedMilliseconds,
                    StatusCode = (int)response.StatusCode
                };

                if (!result.Success)
                {
                    result.ErrorMessage = $"HTTP request failed with status: {response.StatusCode} ({response.ReasonPhrase})";
                }

                _logger.LogInformation("Reachability check for {Address} completed. Status: {Status}, Time: {ResponseTime}ms",
                    url, response.StatusCode, stopwatch.ElapsedMilliseconds);

                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error for {Address}", address);
                
                return new PingResult
                {
                    Success = false,
                    Status = "HttpRequestError",
                    ErrorMessage = $"Network error: {ex.Message}",
                    Address = address
                };
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError(ex, "Timeout error for {Address}", address);
                
                return new PingResult
                {
                    Success = false,
                    Status = "Timeout",
                    ErrorMessage = "Request timed out",
                    Address = address
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking reachability for {Address}", address);
                
                return new PingResult
                {
                    Success = false,
                    Status = "Error",
                    ErrorMessage = ex.Message,
                    Address = address
                };
            }
        }

        private static string EnsureValidUrl(string address)
        {
            // If it's already a valid URL, use it as is
            if (Uri.TryCreate(address, UriKind.Absolute, out var uri) && 
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return address;
            }

            // Try with https first
            if (Uri.TryCreate($"https://{address}", UriKind.Absolute, out _))
            {
                return $"https://{address}";
            }

            // Fall back to http
            return $"http://{address}";
        }
    }
}
