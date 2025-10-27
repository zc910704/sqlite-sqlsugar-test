using SqlSugar;

namespace consoletest
{
    internal class Program
    {
        public static string ConnectionString = @"DataSource=E:\db\sqlite.db";

        static void Main(string[] args)
        {
            var db = new SqlSugarClient(new ConnectionConfig()
            {
                DbType = SqlSugar.DbType.Sqlite,
                ConnectionString = ConnectionString,
                IsAutoCloseConnection = true
            });

            db.Open();

            var query1 = db.Queryable<ProductEntity>()
                .InnerJoin<SellDetailEntity>((p, d) => p.ProductId == d.ProductId && p.Year == d.Year)
                .Where((p, d) => d.ProductId == "A")
                .ToList();

            var query2 = db.Queryable<ProductEntity>()
                .InnerJoin<SellDetailEntity>((p, d) => p.ProductId == d.ProductId && p.Year == d.Year)
                .InnerJoin<ProductDetailEntity>((p, d, pd) => pd.ProductId == p.ProductId)
                .Where((p, d, pd) => d.ProductId == "A")
                .Select((p, d) => new 
                {
                    p.Year,
                    p.ProductId,
                    p.Description,
                    d.Value,
                    Cnt = SqlFunc.AggregateCount(d.Year)
                })
                .MergeTable()
                .GroupBy(a =>
                    new { a.ProductId, a.Year }
                )
                .Where(a => a.Cnt == 2)
                .Select(x => SqlFunc.AggregateCount(x.ProductId))
                .ToList();


            db.Close();


            Console.WriteLine("Hello, World!");
        }
    }
    [SugarTable("product")]
    public class ProductEntity
    {

        [SugarColumn(ColumnName = "product_id")]
        public string ProductId { get; set; }

        [SugarColumn(ColumnName = "year")]
        public string Year { get; set; }


        [SugarColumn(ColumnName = "description")]
        public string Description { get; set; }
    }
    [SugarTable("sell_detail")]
    public class SellDetailEntity
    {

        [SugarColumn(ColumnName = "product_id")]
        public string ProductId { get; set; }

        [SugarColumn(ColumnName = "year")]
        public string Year { get; set; }


        [SugarColumn(ColumnName = "value")]
        public string Value { get; set; }
    }

    [SugarTable("product_detail")]
    public class ProductDetailEntity
    {

        [SugarColumn(ColumnName = "product_id")]
        public string ProductId { get; set; }

        [SugarColumn(ColumnName = "config")]
        public string Config { get; set; }

    }
}
