using System.Diagnostics;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Hubs;
using FypProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FypProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ProjectContext _context;
        private readonly IHubContext<FaceTerminalHub> _hubContext;
        public HomeController(
            ILogger<HomeController> logger,
            ProjectContext context,
            IHubContext<FaceTerminalHub> hubContext)
        {
            _logger = logger;
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public async Task<ActionResult> GetUsers()
        {
            var details = await _context.tblusers.Where(m=>m.status == false).AsNoTracking().ToListAsync();

            var updateStatus = await _context.tblusers.Where(m => m.status == false).ToListAsync();

            if (updateStatus.Any())
            {
                updateStatus.ForEach(x =>
                {
                    x.status = true;
                });

                await _context.SaveChangesAsync();
            }

            return Json(new
            {
                code = 200,
                message="List of users",
                details = details
            });
        }

        [HttpPost]
        public async Task<ActionResult> AddUser(User user)
        {
            var data = _context.tblusers.Add(user);

            await _context.SaveChangesAsync();

           // await _hubContext.Clients.All.SendAsync("ReceiveNewUsers", user);

            return Json(new
            {
                code = 200,
                message = "User Add Successfully",
                details = user
            });
        }

    }
}
