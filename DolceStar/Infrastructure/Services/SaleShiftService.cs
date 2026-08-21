using DolceStar.Domain;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Services
{
    public class SaleShiftService
    {
        private readonly DolceStarDbContext _dbContext = new DolceStarDbContext();

        public async Task<int> OpenShiftAsync(SaleShift saleShift)
        {
            try
            {
                if (saleShift == null)
                {
                    return -2;
                }
                _dbContext.SaleShifts.Add(saleShift);
                await _dbContext.SaveChangesAsync();
                return saleShift.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> CloseShiftAsync(int saleShiftId, decimal totalSale, decimal totalExpense, decimal finalCash, string message)
        {
            try
            {
                var saleShift = await _dbContext.SaleShifts.FindAsync(saleShiftId);
                if (saleShift == null)
                {
                    return -2;
                }
                saleShift.TotalSale = totalSale;
                saleShift.TotalExpense = totalExpense;
                saleShift.FinalCash = finalCash;
                saleShift.Message = message;
                saleShift.Closed = true;
                saleShift.EndTime = DateTime.Now;
                _dbContext.SaleShifts.Update(saleShift);
                await _dbContext.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<SaleShift> GetCurrentShiftAsync()
        {
            try
            {
                return await _dbContext.SaleShifts.FirstOrDefaultAsync(s => !s.Closed);
            }
            catch (Exception ex)
            {
                var saleShift = new SaleShift
                {
                    Id = -1,
                    Message = "Error"
                };
                return saleShift;
            }
        }

        public async Task<List<SaleShift>> GetByDateAsync(DateTime date)
        {
            try
            {
                return await _dbContext.SaleShifts.Where(s => s.StartTime.Date == date.Date).ToListAsync();
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<SaleShift>> GetByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                return await _dbContext.SaleShifts.Where(s => s.StartTime.Date >= startDate.Date && s.StartTime.Date <= endDate.Date).ToListAsync();
            }
            catch
            {
                return null;
            }

        }

        public async Task<SaleShift> GetByIdAsync(int id)
        {
            try
            {
                return await _dbContext.SaleShifts.FindAsync(id);
            }
            catch (Exception ex)
            {
                var saleShift = new SaleShift
                {
                    Id = -1,
                    Message = "Error"
                };
                return saleShift;
            }
        }
    }
}