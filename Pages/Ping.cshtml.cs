using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPingApp.Services;
using System.ComponentModel.DataAnnotations;

namespace RazorPingApp.Pages
{
    public class PingModel : PageModel
    {
        private readonly IPingService _pingService;
        private readonly ILogger<PingModel> _logger;

        public PingModel(IPingService pingService, ILogger<PingModel> logger)
        {
            _pingService = pingService;
            _logger = logger;
        }

        [BindProperty]
        [Required(ErrorMessage = "Please enter an address to check")]
        [Display(Name = "Address to check")]
        public string? Address { get; set; }

        public PingResult? LastPingResult { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                LastPingResult = await _pingService.CheckReachabilityAsync(Address!);
                
                if (LastPingResult.Success)
                {
                    TempData["SuccessMessage"] = $"Host {LastPingResult.Address} is reachable! Response time: {LastPingResult.ResponseTime} ms (HTTP {LastPingResult.StatusCode})";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Host {LastPingResult.Address} is not reachable: {LastPingResult.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during reachability check");
                TempData["ErrorMessage"] = "An error occurred while trying to check the host reachability.";
            }

            return Page();
        }
    }
}
