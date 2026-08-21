using DolceStar.Domain;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Services
{
    public class ExpenseService
    {
        private readonly DolceStarDbContext _dbContext = new DolceStarDbContext();

        public async Task<int> CreateAsync(Expense expense)
        {
            try
            {
                if (expense == null)
                {
                    return -2;
                }
                _dbContext.Expenses.Add(expense);
                await _dbContext.SaveChangesAsync();
                return expense.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<List<Expense>> GetByShiftIdAsync(int saleShiftId)
        {
            try
            {
                return await _dbContext.Expenses.Where(x => x.SaleShiftId == saleShiftId && !x.Deleted).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int> DeleteAsync(int expenseId, int userId)
        {
            try
            {
                var expense = await _dbContext.Expenses.FindAsync(expenseId);
                if (expense == null)
                {
                    return -2;
                }

                expense.DeletedBy = userId;
                expense.DeletedAt = DateTime.Now;
                expense.Deleted = true;

                _dbContext.Expenses.Update(expense);
                await _dbContext.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> UpdateAsync(Expense expense)
        {
            try
            {
                if (expense == null)
                {
                    return -2;
                }

                var existingExpense = await _dbContext.Expenses.FindAsync(expense.Id);
                if (existingExpense == null)
                {
                    return -3;
                }

                existingExpense.Description = expense.Description;
                existingExpense.Amount = expense.Amount;
                existingExpense.Date = DateTime.Now;
                _dbContext.Expenses.Update(existingExpense);
                await _dbContext.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<List<Expense>> GetByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                return await _dbContext.Expenses.Where(x => x.Date >= startDate && x.Date <= endDate).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
}
