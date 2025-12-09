using ElectricVehicleM.GrpcService.MinhNQ.Protos;
using ElectricVehicleM.MVCWebApp.MinhNQ.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElectricVehicleM.MVCWebApp.MinhNQ.Controllers
{
    public class DealersMinhNqController : Controller
    {
        private readonly DealersMinhNqGrpcClient _grpcClient;
        private readonly IConfiguration _configuration;

        public DealersMinhNqController(DealersMinhNqGrpcClient grpcClient, IConfiguration configuration)
        {
            _grpcClient = grpcClient;
            _configuration = configuration;
        }

        // GET: DealersMinhNq
        public async Task<IActionResult> Index()
        {
            try
            {
                var dealers = await _grpcClient.GetAllAsync();
                return View(dealers);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading dealers: {ex.Message}";
                return View(new List<DealerMinhNq>());
            }
        }

        // GET: DealersMinhNq/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var dealer = await _grpcClient.GetByIdAsync(id);
                if (dealer == null || dealer.DealerMinhNqid == 0)
                {
                    return NotFound();
                }
                return View(dealer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading dealer details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: DealersMinhNq/Create
        public async Task<IActionResult> Create()
        {
            await LoadContractsDropdown();
            return View();
        }

        // POST: DealersMinhNq/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DealerMinhNq dealer)
        {
            try
            {
                // Set ContractMinhNqid to null if it's 0 (not selected)
                if (dealer.ContractMinhNqid == 0)
                {
                    dealer.ContractMinhNqid = null;
                }

                // Set default values if not provided
                if (dealer.IsActive == null)
                {
                    dealer.IsActive = true;
                }

                var result = await _grpcClient.CreateAsync(dealer);
                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Dealer created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create dealer. Result was 0.";
                }
                
                await LoadContractsDropdown();
                return View(dealer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating dealer: {ex.Message}";
                await LoadContractsDropdown();
                return View(dealer);
            }
        }

        // GET: DealersMinhNq/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dealer = await _grpcClient.GetByIdAsync(id);
                if (dealer == null || dealer.DealerMinhNqid == 0)
                {
                    return NotFound();
                }
                await LoadContractsDropdown();
                return View(dealer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading dealer for edit: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: DealersMinhNq/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DealerMinhNq dealer)
        {
            if (id != dealer.DealerMinhNqid)
            {
                return BadRequest();
            }

            try
            {
                // Set ContractMinhNqid to null if it's 0 (not selected)
                if (dealer.ContractMinhNqid == 0)
                {
                    dealer.ContractMinhNqid = null;
                }

                if (ModelState.IsValid)
                {
                    var result = await _grpcClient.UpdateAsync(dealer);
                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Dealer updated successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                }
                await LoadContractsDropdown();
                return View(dealer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating dealer: {ex.Message}";
                await LoadContractsDropdown();
                return View(dealer);
            }
        }

        // GET: DealersMinhNq/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dealer = await _grpcClient.GetByIdAsync(id);
                if (dealer == null || dealer.DealerMinhNqid == 0)
                {
                    return NotFound();
                }
                return View(dealer);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading dealer for delete: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: DealersMinhNq/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _grpcClient.DeleteAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Dealer deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete dealer.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting dealer: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Helper method to load contracts for dropdown
        private async Task LoadContractsDropdown()
        {
            try
            {
                // Call API to get contracts from gRPC Service's API controller
                var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);
                
                var grpcUrl = _configuration["GrpcSettings:ServerUrl"];
                
                if (!string.IsNullOrEmpty(grpcUrl))
                {
                    // Keep same port and protocol, just call the API endpoint
                    var apiUrl = $"{grpcUrl}/api/DealerContracts";
                    
                    Console.WriteLine($"[DEBUG] Loading contracts from: {apiUrl}");
                    
                    var response = await httpClient.GetFromJsonAsync<List<ContractDto>>(apiUrl);
                    
                    if (response != null && response.Count > 0)
                    {
                        ViewBag.Contracts = new SelectList(response, "ContractMinhNqid", "DisplayName");
                        Console.WriteLine($"[DEBUG] Loaded {response.Count} contracts");
                        return;
                    }
                }
                
                Console.WriteLine("[DEBUG] No contracts loaded - setting empty list");
                ViewBag.Contracts = new SelectList(Enumerable.Empty<SelectListItem>());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to load contracts: {ex.Message}");
                ViewBag.Contracts = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }
    }

    // DTO for contract dropdown
    public class ContractDto
    {
        public int ContractMinhNqid { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }
}
