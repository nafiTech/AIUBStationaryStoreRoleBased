using System.Data;
using Microsoft.Data.SqlClient;
using AIUBStationeryStore.Models;

namespace AIUBStationeryStore.DataAccess
{
    public static class ProductRepository
    {
        
        public static DataTable GetAll(string search)
        {
            const string sql =
                "SELECT p.ProductId, p.ProductName, p.CategoryId, c.CategoryName AS Category, " +
                "       p.Price, p.StockQuantity, p.Description " +
                "FROM tbl_products p " +
                "INNER JOIN tbl_categories c ON c.CategoryId = p.CategoryId " +
                "WHERE (@Search = N'' OR p.ProductName LIKE N'%' + @Search + N'%' " +
                "                     OR c.CategoryName LIKE N'%' + @Search + N'%') " +
                "ORDER BY p.ProductName";

            return DbHelper.GetTable(sql,
                DbHelper.P("@Search", SqlDbType.NVarChar, search ?? "", 100));
        }

        public static bool Insert(Product p)
        {
            const string sql =
                "INSERT INTO tbl_products (ProductName, CategoryId, Price, StockQuantity, Description) " +
                "VALUES (@Name, @CategoryId, @Price, @Stock, @Description)";

            return DbHelper.Execute(sql,
                DbHelper.P("@Name", SqlDbType.NVarChar, p.ProductName, 150),
                DbHelper.P("@CategoryId", SqlDbType.Int, p.CategoryId),
                PriceParam(p.Price),
                DbHelper.P("@Stock", SqlDbType.Int, p.StockQuantity),
                DbHelper.P("@Description", SqlDbType.NVarChar, p.Description, 500)) > 0;
        }

        public static bool Update(Product p)
        {
            const string sql =
                "UPDATE tbl_products SET ProductName = @Name, CategoryId = @CategoryId, " +
                "Price = @Price, StockQuantity = @Stock, Description = @Description " +
                "WHERE ProductId = @Id";

            return DbHelper.Execute(sql,
                DbHelper.P("@Name", SqlDbType.NVarChar, p.ProductName, 150),
                DbHelper.P("@CategoryId", SqlDbType.Int, p.CategoryId),
                PriceParam(p.Price),
                DbHelper.P("@Stock", SqlDbType.Int, p.StockQuantity),
                DbHelper.P("@Description", SqlDbType.NVarChar, p.Description, 500),
                DbHelper.P("@Id", SqlDbType.Int, p.ProductId)) > 0;
        }

        public static bool Delete(int productId)
        {
            return DbHelper.Execute(
                "DELETE FROM tbl_products WHERE ProductId = @Id",
                DbHelper.P("@Id", SqlDbType.Int, productId)) > 0;
        }

        private static SqlParameter PriceParam(decimal price)
        {
            return new SqlParameter("@Price", SqlDbType.Decimal)
            {
                Precision = 10,
                Scale = 2,
                Value = price
            };
        }
    }
}
