using ShortURL.DTOs;

namespace ShortURL.Interfaces
{
    public interface IUrlInterface
    {
        Task<ShortURLDTO> GetUrl(string shortCode);
        Task<ShortURLDTO> UploadUrl(NewUrlDTO newUrlDTO);
        Task<bool> DeleteUrl(string shortCode);
        Task<bool> UpdateUrl(NewUrlDTO newUrlDTO, string shortCode);
        Task<UrlStatsDTO> GetUrlStats(string shortCode);
    }
}