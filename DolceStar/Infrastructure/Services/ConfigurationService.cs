using DolceStar.Domain;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Services
{
    public class ConfigurationService
    {
        private readonly DolceStarDbContext _dbContext = new DolceStarDbContext();

        public async Task<int> CreateAsync(Configuration configuration)
        {
            try
            {
                if (configuration == null)
                {
                    return -2;
                }
                _dbContext.Configuration.Add(configuration);
                await _dbContext.SaveChangesAsync();
                return configuration.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<Configuration> GetAsync()
        {
            try
            {
                return await _dbContext.Configuration.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                var configuration = new Configuration
                {
                    Id = -1,
                    BusinessName = "Error"
                };
                return configuration;
            }
        }

        public async Task<bool> ExistAsync()
        {
            try
            {
                return await _dbContext.Configuration.AnyAsync();
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<int> UpdateAsync(Configuration configuration)
        {
            try
            {
                if (configuration == null)
                {
                    return -2;
                }

                var existingConfiguration = await _dbContext.Configuration.FirstOrDefaultAsync();
                if (existingConfiguration == null)
                {
                    return -3;
                }

                existingConfiguration.BusinessName = configuration.BusinessName;
                existingConfiguration.RFC = configuration.RFC;
                existingConfiguration.Cellphone = configuration.Cellphone;
                existingConfiguration.Phone = configuration.Phone;
                existingConfiguration.State = configuration.State;
                existingConfiguration.City = configuration.City;
                existingConfiguration.CP = configuration.CP;
                existingConfiguration.Neighborhood = configuration.Neighborhood;
                existingConfiguration.Streat = configuration.Streat;
                existingConfiguration.NumExt = configuration.NumExt;
                existingConfiguration.NumInt = configuration.NumInt;
                existingConfiguration.Logo = configuration.Logo;
                existingConfiguration.TicketPrinter = configuration.TicketPrinter;

                _dbContext.Configuration.Update(existingConfiguration);
                await _dbContext.SaveChangesAsync();
                return configuration.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
    }
}
