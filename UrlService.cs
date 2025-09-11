using Microsoft.EntityFrameworkCore;
using ShortURL.Context;
using ShortURL.DTOs;
using ShortURL.Entities;
using ShortURL.Interfaces;

namespace ShortURL.Services
{
    public class UrlService(ApplicationDbContext context) : IUrlInterface
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<bool> DeleteUrl(string shortCode)
        {
            var exists = await _context.Urls.SingleOrDefaultAsync(c => c.ShortCode == shortCode);

            if (exists is null)
            {
                //be careful of returning notfound because youre letting the user know that a record with that id exists
                // return Results.NotFound();
                return false;
            }

            //we can do this too
            // SUrl sUrl = new SUrl()
            // {
            //     Id = 2
            // };
            // _context.Entry(sUrl).State = EntityState.Deleted;
            // await _context.SaveChangesAsync();
            //^^the problem with this is that the Entity (in my case) needs to be populated on all fields, not just the Id/shortcode
            //due to the 'required' keyword on the class

            _context.Urls.Remove(exists);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ShortURLDTO> GetUrl(string shortCode)
        {
            var model = await _context.Urls.Where(u => u.ShortCode == shortCode).FirstOrDefaultAsync();

            if (model is null)
            {
                // return Results.NotFound();
                return null;
            }

            int newCount = model.AccessCount + 1;
            model.AccessCount = newCount;
            _context.Urls.Update(model);
            await _context.SaveChangesAsync();

            var dto = new ShortURLDTO()
            {
                Url = model.Url,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                ShortCode = model.ShortCode,
            };

            return dto;
        }

        public async Task<UrlStatsDTO> GetUrlStats(string shortCode)
        {
            var model = await _context.Urls.Where(u => u.ShortCode == shortCode).FirstOrDefaultAsync();

            if (model is null)
            {
                // return Results.NotFound();
                return null;
            }
            var dto = new UrlStatsDTO()
            {
                Url = model.Url,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                ShortCode = model.ShortCode,
                AccessCount = model.AccessCount
            };

            return dto;
        }

        public async Task<bool> UpdateUrl(NewUrlDTO newUrlDTO, string shortCode)
        {
            var modelToUpdate = await _context.Urls.FirstOrDefaultAsync(c => c.ShortCode == shortCode);

            if (modelToUpdate is null)
            {
                // return Results.BadRequest();
                return false;
            }

            modelToUpdate.Url = newUrlDTO.Url;
            modelToUpdate.UpdatedAt = DateTime.UtcNow;

            _context.Entry(modelToUpdate).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ShortURLDTO> UploadUrl(NewUrlDTO newUrlDTO)
        {
            var exists = await _context.Urls.AnyAsync(c => c.Url == newUrlDTO.Url);

            if (exists)
            {
                // return Results.BadRequest();
                return null;
            }

            string code = GenerateShortCode();

            while (await _context.Urls.FirstOrDefaultAsync(c => c.ShortCode == code) is not null)
            {
                code = GenerateShortCode();
            }


            var model = new SUrl()
            {
                Url = newUrlDTO.Url,
                ShortCode = code,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                AccessCount = 0
            };

            _context.Add<SUrl>(model);

            var id = await _context.SaveChangesAsync();

            var lookup = await _context.Urls.FindAsync(id);

            if (lookup is null)
            {
                return null;
            }

            var dto = new ShortURLDTO()
            {
                ShortCode = lookup.ShortCode,
                CreatedAt = lookup.CreatedAt,
                UpdatedAt = lookup.UpdatedAt,
                Url = lookup.Url
            };

            return dto;
        }

        static string GenerateShortCode()
        {
            int length = 6;
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}