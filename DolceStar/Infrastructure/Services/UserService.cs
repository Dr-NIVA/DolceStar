using DolceStar.Domain;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Services
{
    public class UserService
    {
        private readonly DolceStarDbContext _dbContext;
        public UserService()
        {
            _dbContext = new DolceStarDbContext();
        }

        public async Task<int> CreateAsync(User user)
        {
            try
            {
                if (user == null)
                {
                    return -2;
                }

                var existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Username == user.Username);

                if (existingUser != null)
                {
                    return -3;
                }

                user.AddDate = DateTime.Now;

                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();

                return user.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<User> LogInAsync(string username, string password)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Username == username && x.Password == password && !x.Deleted);

                if (user == null)
                {
                    var res = new User();
                    res.Id = -1;
                    return res;
                }

                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<User> GetByIdAsync(int id)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
                if (user == null)
                {
                    var res = new User();
                    res.Id = -1;
                    return res;
                }
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<User>> GetAllAsync()
        {
            try
            {
                var users = await _dbContext.Users.ToListAsync();
                return users;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int> DeleteAsync(int id, int userId)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
                if (user == null)
                {
                    return -2;
                }

                user.Deleted = true;
                user.DeletedBy = userId;
                user.DeletedAt = DateTime.Now;

                _dbContext.Users.Update(user);
                await _dbContext.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> UpdateAsync(User user)
        {
            try
            {
                var existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == user.Id);
                if (existingUser == null)
                {
                    return -2;
                }

                var checkUsername = await _dbContext.Users.FirstOrDefaultAsync(x => x.Username == user.Username && x.Id != user.Id);

                if (checkUsername != null)
                {
                    return -3;
                }

                existingUser.Name = user.Name;
                existingUser.Username = user.Username;
                existingUser.Password = user.Password;
                existingUser.Admin = user.Admin;
                _dbContext.Users.Update(existingUser);
                await _dbContext.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> ActiveAsync(int userId, int adminId)
        {
            try
            {
                var existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (existingUser == null)
                {
                    return -2;
                }

                existingUser.DeletedAt = DateTime.Now;
                existingUser.Deleted = false;
                existingUser.DeletedBy = adminId;

                _dbContext.Users.Update(existingUser);
                await _dbContext.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<bool> ExistAsync()
        {
            try
            {
                return await _dbContext.Users.AnyAsync();
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
