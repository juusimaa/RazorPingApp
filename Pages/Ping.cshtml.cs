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
        [Required(ErrorMessage = "Please enter an address to ping")]
        [Display(Name = "Address to ping")]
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
                LastPingResult = await _pingService.PingAsync(Address!);
                
                if (LastPingResult.Success)
                {
                    TempData["SuccessMessage"] = $"Ping to {LastPingResult.Address} successful! Response time: {LastPingResult.RoundtripTime} ms";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Ping to {LastPingResult.Address} failed: {LastPingResult.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during ping operation");
                TempData["ErrorMessage"] = "An error occurred while trying to ping the address.";
            }

            return Page();
        }
    }
}
