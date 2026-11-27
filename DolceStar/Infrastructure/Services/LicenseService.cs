using DolceStar.Domain;
using DolceStar.Domain.Dtos;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DolceStar.Infrastructure.Services
{
    public class LicenseService
    {
       private readonly DolceStarDbContext _context = new DolceStarDbContext();
        public async Task<License> GetLicenseInfoAsync()
        {
            try
            {
                var license = await _context.Licenses.FirstOrDefaultAsync();
                if (license == null)
                {
                    var res = new License();
                    res.LicenseId = "";
                    return res;
                }
                return license;
            }
            catch
            {
                return null;
            }
        }

        public async Task<int> UpdateLicenseInfoAsync(License license)
        {
            try
            {
                if (license == null)
                {
                    return -2;
                }

                var item = await _context.Licenses.FirstOrDefaultAsync(x => x.LicenseId == license.LicenseId && x.ClientId == license.ClientId);

                if (item == null)
                {
                    return -3;
                }

                item.ExpirationDate = license.ExpirationDate;
                item.Active = license.Active;

                _context.Licenses.Update(item);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<LicenseStatusDto> RequestLicenseStatusAsync(RequestLicenseDto body)
        {
            try
            {
                HttpClient client = new HttpClient();
                var ApiKey = Environment.GetEnvironmentVariable("DolceApiKey");

                client.BaseAddress = new Uri($"https://neonconstellarchecklicensefunction-axg8b6abgqfgbahc.mexicocentral-01.azurewebsites.net/api/checklicense?code={ApiKey}");

                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; AcmeInc/1.0)");

                var res = await client.PostAsync("", new StringContent(System.Text.Json.JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json"));
                if (res.IsSuccessStatusCode)
                {
                    var content = await res.Content.ReadAsStringAsync();
                    var responce = System.Text.Json.JsonSerializer.Deserialize<NeonResponce<LicenseStatusDto>>(content,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    if (responce.ErrorMessage != null)
                    {
                        responce.Data.ErrorMessage = responce.ErrorMessage;
                    }
                    return responce.Data;
                }

                return new LicenseStatusDto { isActive = false, ExpirationDate = DateTime.MinValue, ErrorMessage = $"Codigo de error: {res.StatusCode}" };
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int> AddLicenseInfoAsync(License license)
        {
            try
            {
                if (license == null)
                {
                    return -2;
                }
                _context.Licenses.Add(license);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> DeleteLicenseInfoAsync(string licenseId, string clientId)
        {
            try
            {
                var item = await _context.Licenses.FirstOrDefaultAsync(x => x.LicenseId == licenseId || x.ClientId == clientId);
                if (item == null)
                {
                    return -2;
                }
                _context.Licenses.Remove(item);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
    }
}
