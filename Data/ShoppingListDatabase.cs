using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using SuciuDenisaLab7.Models;

namespace SuciuDenisaLab7.Data
{
    public class ShoppingListDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public ShoppingListDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);

            _database.CreateTableAsync<Shop>().Wait();
            _database.CreateTableAsync<ShopList>().Wait();
            _database.CreateTableAsync<Product>().Wait();
            _database.CreateTableAsync<ListProduct>().Wait();
        }

        public Task<List<Shop>> GetShopsAsync()
        {
            return _database.Table<Shop>().ToListAsync();
        }

        public Task<int> SaveShopAsync(Shop shop)
        {
            if (shop.ID != 0)
                return _database.UpdateAsync(shop);
            else
                return _database.InsertAsync(shop);
        }

        public Task<List<ShopList>> GetShopListsAsync()
        {
            return _database.Table<ShopList>().ToListAsync();
        }

        public Task<ShopList> GetShopListAsync(int id)
        {
            return _database.Table<ShopList>()
                            .Where(i => i.ID == id)
                            .FirstOrDefaultAsync();
        }

        public Task<int> SaveShopListAsync(ShopList slist)
        {
            if (slist.ID != 0)
                return _database.UpdateAsync(slist);
            else
                return _database.InsertAsync(slist);
        }

        public Task<int> DeleteShopListAsync(ShopList slist)
        {
            return _database.DeleteAsync(slist);
        }


        public Task<List<Product>> GetProductsAsync()
        {
            return _database.Table<Product>().ToListAsync();
        }

        public Task<int> SaveProductAsync(Product product)
        {
            if (product.ID != 0)
                return _database.UpdateAsync(product);
            else
                return _database.InsertAsync(product);
        }

        public Task<int> DeleteProductAsync(Product product)
        {
            return _database.DeleteAsync(product);
        }

        public Task<int> SaveListProductAsync(ListProduct listp)
        {
            if (listp.ID != 0)
                return _database.UpdateAsync(listp);
            else
                return _database.InsertAsync(listp);
        }

        public Task<int> DeleteListProductAsync(ListProduct listp)
        {
            return _database.DeleteAsync(listp);
        }

        public Task<List<ListProduct>> GetListProductsAsync(int shoplistid)
        {
            return _database.QueryAsync<ListProduct>(
                "SELECT LP.ID, LP.ShopListID, LP.ProductID, P.Description AS ProductName " +
                "FROM ListProduct LP " +
                "INNER JOIN Product P ON P.ID = LP.ProductID " +
                "WHERE LP.ShopListID = ?",
                shoplistid
            );
        }
    }
}
