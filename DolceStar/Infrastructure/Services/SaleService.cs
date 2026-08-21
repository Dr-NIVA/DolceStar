using DolceStar.Domain;
using DolceStar.Infrastructure.Database;

namespace DolceStar.Infrastructure.Services
{
    public class SaleService
    {
        private readonly DolceStarDbContext _dbContext = new DolceStarDbContext();

        #region Account

        public async Task<int> CreateAccountAsync(Account account)
        {
            try
            {
                if (account == null)
                {
                    return -2;
                }
                _dbContext.Accounts.Add(account);

                await _dbContext.SaveChangesAsync();

                var table = await _dbContext.Tables.FindAsync(account.TableId);
                if (table == null)
                {
                    return -3;
                }

                table.TemporalAccountId = account.Id;
                _dbContext.Tables.Update(table);
                await _dbContext.SaveChangesAsync();

                return account.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<Account> GetAccountByIdAsync(int id)
        {
            try
            {
                return await _dbContext.Accounts.FindAsync(id);
            }
            catch (Exception ex)
            {
                var account = new Account
                {
                    Id = -1,
                    TableId = -1,
                    CreatedAt = DateTime.MinValue,
                    UpdatedAt = DateTime.MinValue,
                };
                return account;
            }
        }

        #endregion

        #region Sale



        #endregion
    }
}
