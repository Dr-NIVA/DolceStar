using DolceStar.Domain;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Services
{
    public class TableService
    {
        private readonly DolceStarDbContext _dbContext = new DolceStarDbContext();
        #region TableGroup
        public async Task<int> CreateTableGroupAsync(TableGroup tableGroup)
        {
            {
                try
                {
                    if (tableGroup == null)
                    {
                        return -2;
                    }
                    _dbContext.TableGroups.Add(tableGroup);
                    await _dbContext.SaveChangesAsync();
                    return tableGroup.Id;
                }
                catch (Exception ex)
                {
                    return -1;
                }
            }
        }

        public async Task<List<TableGroup>> GetTableGroupsAsync()
        {
            try
            {
                return await _dbContext.TableGroups.ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TableGroup> GetTableGroupByIdAsync(int id)
        {
            try
            {
                return await _dbContext.TableGroups.FindAsync(id);
            }
            catch (Exception ex)
            {
                var tableGroup = new TableGroup
                {
                    Id = -1,
                    Name = "Error",
                    Color = ""
                };
                return tableGroup;
            }
        }

        public async Task<int> UpdateTableGroupAsync(TableGroup tableGroup)
        {
            try
            {
                if (tableGroup == null)
                {
                    return -2;
                }

                var existingTableGroup = await _dbContext.TableGroups.FindAsync(tableGroup.Id);
                if (existingTableGroup == null) {
                    return -3;
                }               

                existingTableGroup.Name = tableGroup.Name;
                existingTableGroup.Color = tableGroup.Color;

                _dbContext.TableGroups.Update(existingTableGroup);
                await _dbContext.SaveChangesAsync();
                return tableGroup.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> DeleteTableGroupAsync(int id, int userId)
        {
            try
            {
                var tableGroup = await _dbContext.TableGroups.FindAsync(id);
                if (tableGroup == null)
                {
                    return -2;
                }
                tableGroup.Deleted = true;
                tableGroup.DeletedBy = userId;

                var tables = await _dbContext.Tables.Where(t => t.TableGroupId == tableGroup.Id).ToListAsync();
                if (tables.Count > 0)
                {
                    return -3;
                }

                _dbContext.TableGroups.Update(tableGroup);
                await _dbContext.SaveChangesAsync();
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        #endregion

        #region Table
        
        public async Task<int> CreateTableAsync(Table table)
        {
            try
            {
                if (table == null)
                {
                    return -2;
                }
                _dbContext.Tables.Add(table);
                await _dbContext.SaveChangesAsync();
                return table.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<List<Table>> GetTablesAsync()
        {
            try
            {
                return await _dbContext.Tables.Where(x => !x.Deleted).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Table> GetTableByIdAsync(int id)
        {
            try
            {
                return await _dbContext.Tables.FindAsync(id);
            }
            catch (Exception ex)
            {
                var table = new Table
                {
                    Id = -1,
                    Name = "Error",
                    Status = tableStatus.Available
                };
                return table;
            }
        }

        public async Task<int> UpdateTableAsync(Table table)
        {
            try
            {
                if (table == null)
                {
                    return -2;
                }
                var existingTable = await _dbContext.Tables.FindAsync(table.Id);
                if (existingTable == null) {
                    return -3;
                }               
                existingTable.Name = table.Name;
                _dbContext.Tables.Update(existingTable);
                await _dbContext.SaveChangesAsync();
                return table.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> DeleteTableAsync(int id, int userId)
        {
            try
            {
                var table = await _dbContext.Tables.FindAsync(id);
                if (table == null)
                {
                    return -2;
                }
                table.Deleted = true;
                table.DeletedBy = userId;
                _dbContext.Tables.Update(table);
                await _dbContext.SaveChangesAsync();
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        #endregion
    }
}
