using System;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityDashboard.Api.Data;
using SecurityDashboard.Api.Models;

namespace SecurityDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VulnerabilitiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VulnerabilitiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Vulnerabilities
                .OrderByDescending(v => v.LastSeen)
                .ToListAsync();
            return Ok(data);
        }
    }
}


