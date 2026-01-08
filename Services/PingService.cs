using System.Net.NetworkInformation;
using System.Net;

namespace RazorPingApp.Services
{
    public class PingService : IPingService
    {
        private readonly ILogger<PingService> _logger;

        public PingService(ILogger<PingService> logger)
        {
            _logger = logger;
        }

        public async Task<PingResult> PingAsync(string address)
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
                using var ping = new Ping();
                var options = new PingOptions
                {
                    DontFragment = true
                };

                var buffer = new byte[32];
                var timeout = 5000;

                _logger.LogInformation("Pinging {Address}", address);

                var reply = await ping.SendPingAsync(address, timeout, buffer, options);

                var result = new PingResult
                {
                    Address = address,
                    Success = reply.Status == IPStatus.Success,
                    Status = reply.Status.ToString(),
                    RoundtripTime = reply.RoundtripTime
                };

                if (!result.Success)
                {
                    result.ErrorMessage = $"Ping failed: {reply.Status}";
                }

                _logger.LogInformation("Ping to {Address} completed. Status: {Status}, Time: {RoundtripTime}ms",
                    address, reply.Status, reply.RoundtripTime);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pinging {Address}", address);
                
                return new PingResult
                {
                    Success = false,
                    Status = "Error",
                    ErrorMessage = ex.Message,
                    Address = address
                };
            }
        }
    }
}
