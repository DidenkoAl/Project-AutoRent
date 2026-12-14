using System.Data;
using Microsoft.Data.Sqlite;

namespace ExamDataApp.Data
{
    /// <summary>
    /// Запись таблицы Exam.
    /// </summary>
    public class ExamRecord
    {
        public int Id { get; set; }
        public string LastName { get; set; } = "";
        public string Subject { get; set; } = "";
        public int Grade { get; set; }
    }

    /// <summary>
    /// Доступ к таблице Exam через ADO.NET (провайдер Microsoft.Data.Sqlite).
    /// В методичке использовалась база MS Access и OleDbConnection — на macOS их нет,
    /// поэтому база — файл SQLite exam.db, а классы те же по смыслу:
    /// Connection -> Command -> DataReader -> DataTable/DataSet.
    /// </summary>
    public class ExamRepository
    {
        private readonly string _connectionString;

        public ExamRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Создание таблицы и начальных данных при первом запуске.
        /// </summary>
        public void EnsureCreated()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using (var create = connection.CreateCommand())
            {
                create.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Exam (
                        Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                        LastName TEXT    NOT NULL,
                        Subject  TEXT    NOT NULL,
                        Grade    INTEGER NOT NULL CHECK (Grade BETWEEN 2 AND 5)
                    );";
                create.ExecuteNonQuery();
            }

            using var count = connection.CreateCommand();
            count.CommandText = "SELECT COUNT(*) FROM Exam;";
            long rows = (long)(count.ExecuteScalar() ?? 0L);
            if (rows > 0) return;

            var seed = new (string LastName, string Subject, int Grade)[]
            {
                ("Иванов", "Проектирование интернет-приложений", 5),
                ("Петров", "Проектирование интернет-приложений", 4),
                ("Сидоров", "Проектирование интернет-приложений", 3),
                ("Кузнецова", "Базы данных", 5),
                ("Смирнов", "Базы данных", 4),
                ("Васильева", "Базы данных", 5),
                ("Попов", "Математическое моделирование", 3),
                ("Новикова", "Математическое моделирование", 4),
                ("Морозов", "Вычислительные системы и сети", 2),
                ("Волкова", "Вычислительные системы и сети", 5),
                ("Соколов", "Методы прогнозирования", 4),
                ("Лебедева", "Методы прогнозирования", 5)
            };

            using var transaction = connection.BeginTransaction();
            foreach (var s in seed)
            {
                using var insert = connection.CreateCommand();
                insert.Transaction = transaction;
                // параметризованный запрос защищает от SQL-инъекций
                insert.CommandText = "INSERT INTO Exam (LastName, Subject, Grade) VALUES ($last, $subject, $grade);";
                insert.Parameters.AddWithValue("$last", s.LastName);
                insert.Parameters.AddWithValue("$subject", s.Subject);
                insert.Parameters.AddWithValue("$grade", s.Grade);
                insert.ExecuteNonQuery();
            }
            transaction.Commit();
        }

        /// <summary>
        /// Загрузка таблицы в DataSet (как в примере методички с OleDbDataAdapter.Fill).
        /// Сортировка разрешена только по известным столбцам.
        /// </summary>
        public DataSet GetDataSet(string sortColumn, bool descending)
        {
            string[] allowed = { "Id", "LastName", "Subject", "Grade" };
            if (!allowed.Contains(sortColumn)) sortColumn = "Id";
            string direction = descending ? "DESC" : "ASC";

            var dataSet = new DataSet("exams");
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT Id, LastName, Subject, Grade FROM Exam ORDER BY {sortColumn} {direction}, Id;";
            using SqliteDataReader reader = command.ExecuteReader();

            var table = new DataTable("Exam");
            table.Load(reader);          // заполнение DataTable из DataReader
            dataSet.Tables.Add(table);
            return dataSet;
        }

        public List<ExamRecord> GetAll(string sortColumn = "Id", bool descending = false)
        {
            DataTable table = GetDataSet(sortColumn, descending).Tables["Exam"]!;
            var list = new List<ExamRecord>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new ExamRecord
                {
                    Id = Convert.ToInt32(row["Id"]),
                    LastName = row["LastName"].ToString() ?? "",
                    Subject = row["Subject"].ToString() ?? "",
                    Grade = Convert.ToInt32(row["Grade"])
                });
            }
            return list;
        }

        public ExamRecord? GetById(int id) => GetAll().FirstOrDefault(r => r.Id == id);

        public void Insert(ExamRecord record)
        {
            Execute("INSERT INTO Exam (LastName, Subject, Grade) VALUES ($last, $subject, $grade);",
                ("$last", record.LastName), ("$subject", record.Subject), ("$grade", record.Grade));
        }

        public void Update(ExamRecord record)
        {
            Execute("UPDATE Exam SET LastName = $last, Subject = $subject, Grade = $grade WHERE Id = $id;",
                ("$last", record.LastName), ("$subject", record.Subject), ("$grade", record.Grade), ("$id", record.Id));
        }

        public void Delete(int id)
        {
            Execute("DELETE FROM Exam WHERE Id = $id;", ("$id", id));
        }

        private void Execute(string sql, params (string Name, object Value)[] parameters)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var p in parameters)
            {
                command.Parameters.AddWithValue(p.Name, p.Value);
            }
            command.ExecuteNonQuery();
        }
    }
}
