using System.Data;
using AIUBStationeryStore.Models;

namespace AIUBStationeryStore.DataAccess
{
    public static class CategoryRepository
    {
        public static DataTable GetAll()
        {
            return DbHelper.GetTable(
                "SELECT CategoryId, CategoryName FROM tbl_categories ORDER BY CategoryName");
        }

        
        public static void Insert(Category c)
        {
            DbHelper.Execute(
                "INSERT INTO tbl_categories (CategoryName) VALUES (@Name)",
                DbHelper.P("@Name", SqlDbType.NVarChar, c.CategoryName, 100));
        }

        public static bool Update(Category c)
        {
            return DbHelper.Execute(
                "UPDATE tbl_categories SET CategoryName = @Name WHERE CategoryId = @Id",
                DbHelper.P("@Name", SqlDbType.NVarChar, c.CategoryName, 100),
                DbHelper.P("@Id", SqlDbType.Int, c.CategoryId)) > 0;
        }

        
        public static bool Delete(int categoryId)
        {
            return DbHelper.Execute(
                "DELETE FROM tbl_categories WHERE CategoryId = @Id",
                DbHelper.P("@Id", SqlDbType.Int, categoryId)) > 0;
        }
    }
}
