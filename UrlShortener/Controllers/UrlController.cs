using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Controllers
{
    [ApiController]
    public class UrlController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IUrlShorteningService _urlService;

        public UrlController(AppDbContext context, IUrlShorteningService urlService)
        {
            _context = context;
            _urlService = urlService;
        }

        [HttpPost("api/shorten")]
        public async Task<IActionResult> ShortenUrl([FromBody] ShortenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Url))
            {
                return BadRequest("URL is required.");
            }

            if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
            {
                return BadRequest("Invalid URL format.");
            }

            var shortCode = _urlService.GenerateShortCode();

            // Ensure uniqueness (simple retry logic)
            while (await _context.UrlMappings.AnyAsync(u => u.ShortCode == shortCode))
            {
                shortCode = _urlService.GenerateShortCode();
            }

            var mapping = new UrlMapping
            {
                OriginalUrl = request.Url,
                ShortCode = shortCode
            };

            _context.UrlMappings.Add(mapping);
            await _context.SaveChangesAsync();

            var shortUrl = $"{Request.Scheme}://{Request.Host}/{shortCode}";

            return Ok(new { ShortCode = shortCode, ShortUrl = shortUrl });
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> RedirectToUrl(string code)
        {
            var mapping = await _context.UrlMappings.FirstOrDefaultAsync(u => u.ShortCode == code);

            if (mapping == null)
            {
                return NotFound();
            }

            return Redirect(mapping.OriginalUrl);
        }
    }

    public class ShortenRequest
    {
        public string Url { get; set; }
    }
}
