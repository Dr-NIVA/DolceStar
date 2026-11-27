using DolceStar.Domain;
using DolceStar.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Services
{
    public class ProductService
    {
        private readonly DolceStarDbContext _dbContext;

        public ProductService()
        {
            _dbContext = new DolceStarDbContext();
        }

        #region Product Category

        public async Task<int> CreateCategoryAsync(ProductCategory category)
        {
            try
            {
                if (category == null)
                {
                    return -2;
                }

                _dbContext.ProductCategories.Add(category);
                await _dbContext.SaveChangesAsync();
                return category.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<List<ProductCategory>> GetCategoriesAsync()
        {
            try
            {
                return await _dbContext.ProductCategories.Where(x => !x.Deleted).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<ProductCategory> GetCategoryByIdAsync(int id)
        {
            try
            {
                return await _dbContext.ProductCategories.FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);
            }
            catch (Exception ex)
            {
                var category = new ProductCategory
                {
                    Id = -1,
                    Name = "Error",
                    Color = 0
                };
                return category;
            }
        }

        public async Task<int> UpdateCategoryAsync(ProductCategory category)
        {
            try
            {
                if (category == null)
                {
                    return -2;
                }

                var existingCategory = await _dbContext.ProductCategories.FindAsync(category.Id);

                if (existingCategory == null)
                {
                    return -3;
                }

                existingCategory.Name = category.Name;
                existingCategory.Color = category.Color;
                _dbContext.ProductCategories.Update(existingCategory);
                await _dbContext.SaveChangesAsync();
                return existingCategory.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> DeleteCategoryAsync(int id, int userId)
        {
            try
            {
                var category = await _dbContext.ProductCategories.FindAsync(id);
                if (category == null)
                {
                    return -2;
                }

                category.Deleted = true;
                category.DeletedBy = userId;
                category.DeletedAt = DateTime.Now;

                _dbContext.ProductCategories.Update(category);
                await _dbContext.SaveChangesAsync();
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        #endregion

        #region Product

        public async Task<int> CreateProductAsync(Product product)
        {
            try
            {
                if (product == null)
                {
                    return -2;
                }
                _dbContext.Products.Add(product);
                await _dbContext.SaveChangesAsync();
                return product.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            try
            {
                return await _dbContext.Products.Where(x => !x.Deleted).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            try
            {
                return await _dbContext.Products.Where(x => x.ProductCategoryId == categoryId).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            try
            {
                return await _dbContext.Products.FindAsync(id);
            }
            catch (Exception ex)
            {
                var product = new Product
                {
                    Id = -1,
                    Name = "Error",
                    Price = 0,
                    Stock = 0,
                    NeedStock = false
                };
                return product;
            }
        }

        public async Task<int> UpdateProductAsync(Product product)
        {
            try
            {
                if (product == null)
                {
                    return -2;
                }
                var existingProduct = await _dbContext.Products.FindAsync(product.Id);
                if (existingProduct == null)
                {
                    return -3;
                }
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Stock = product.Stock;
                existingProduct.NeedStock = product.NeedStock;
                existingProduct.ProductCategoryId = product.ProductCategoryId;
                existingProduct.UpdatedAt = DateTime.Now;
                _dbContext.Products.Update(existingProduct);
                await _dbContext.SaveChangesAsync();
                return existingProduct.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> DeleteProductAsync(int id, int userId)
        {
            try
            {
                var product = await _dbContext.Products.FindAsync(id);
                if (product == null)
                {
                    return -2;
                }
                product.Deleted = true;
                product.DeletedBy = userId;
                product.UpdatedAt = DateTime.Now;
                product.DeletedAt = DateTime.Now;
                _dbContext.Products.Update(product);
                await _dbContext.SaveChangesAsync();
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        #endregion

        #region AddOn

        public async Task<int> CreateAddOnAsync(AddOn addOn)
        {
            try
            {
                if (addOn == null)
                {
                    return -2;
                }
                _dbContext.AddOns.Add(addOn);
                await _dbContext.SaveChangesAsync();
                return addOn.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<List<AddOn>> GetAddOnsAsync()
        {
            try
            {
                return await _dbContext.AddOns.Where(x => !x.Deleted).ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<AddOn>> GetAllAddOnsAsync()
        {
            try
            {
                return await _dbContext.AddOns.ToListAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<AddOn> GetAddOnByIdAsync(int id)
        {
            try
            {
                return await _dbContext.AddOns.FindAsync(id);
            }
            catch (Exception ex)
            {
                var addOn = new AddOn
                {
                    Id = -1,
                    Name = "Error",
                    Price = 0
                };
                return addOn;
            }
        }

        public async Task<int> UpdateAddOnAsync(AddOn addOn)
        {
            try
            {
                if (addOn == null)
                {
                    return -2;
                }

                var existingAddOn = await _dbContext.AddOns.FindAsync(addOn.Id);
                if (existingAddOn == null)
                {
                    return -3;
                }

                existingAddOn.Name = addOn.Name;
                existingAddOn.Price = addOn.Price;
                existingAddOn.UpdatedAt = DateTime.Now;

                _dbContext.AddOns.Update(existingAddOn);
                await _dbContext.SaveChangesAsync();

                return existingAddOn.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> DeleteAddOnAsync(int id, int userId)
        {
            try
            {
                var addOn = await _dbContext.AddOns.FindAsync(id);
                if (addOn == null)
                {
                    return -2;
                }

                addOn.Deleted = true;
                addOn.DeletedBy = userId;
                addOn.DeletedAt = DateTime.Now;
                _dbContext.AddOns.Update(addOn);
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
