using Dapper;
using Model;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DataLayer
{
    /// <summary>
    /// реализует операции с бд с помощью Dapper
    /// </summary>
    public class DapperRepository : IRepository<StepRecord>
    {
        /// <summary>
        /// подключение к бд
        /// </summary>
        private readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["StepCounter"].ConnectionString;

        public IEnumerable<StepRecord> GetList()
        {
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                db.Open();

                return db.Query<StepRecord>(
                    "SELECT * FROM StepRecords").ToList();
            }
        }

        /// <summary>
        /// находит запись по её ID
        /// </summary>
        /// <param name="id">ID записи</param>
        /// <returns>найденный объект или значение null</returns>
        public StepRecord Get(int id)
        {
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                db.Open();

                return db.QueryFirstOrDefault<StepRecord>(
                    "SELECT * FROM StepRecords WHERE Id = @Id",
                    new { Id = id });
            }
        }

        /// <summary>
        /// обновляет данные
        /// </summary>
        /// <param name="item">объект с обновлёнными данными</param>
        public void Update(StepRecord item)
        {
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                db.Open();

                db.Execute(
                    "UPDATE StepRecords SET Date = @Date, Steps = @Steps, " +
                    "Distance = @Distance, Calories = @Calories WHERE Id = @Id",
                    item);
            }
        }

        /// <summary>
        /// удаляет запись
        /// </summary>
        /// <param name="id">ID удаляемой записи</param>
        public void Delete(int id)
        {
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                db.Open();

                db.Execute(
                    "DELETE FROM StepRecords WHERE Id = @Id",
                    new { Id = id });
            }
        }

        /// <summary>
        /// добавляет новую запись в таблицу StepRecords
        /// </summary>
        /// <param name="item">объект который необходимо сохранить</param>
        public void Create(StepRecord item)
        {
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                db.Open();

                db.Execute(
                    "INSERT INTO StepRecords (Id, Date, Steps, Distance, Calories) " +
                    "VALUES (@Id, @Date, @Steps, @Distance, @Calories)",
                    item);
            }
        }
    }
}
