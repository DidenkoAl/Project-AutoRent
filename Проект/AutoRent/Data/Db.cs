using System.Data;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>
    /// Фабрика подключений ADO.NET к базе данных SQLite.
    /// Строка подключения берётся из appsettings.json (ConnectionStrings:AutoRentDb).
    /// </summary>
    public class Db
    {
        private readonly string _connectionString;

        public Db(IConfiguration configuration, IWebHostEnvironment env)
        {
            string cs = configuration.GetConnectionString("AutoRentDb")
                        ?? "Data Source=App_Data/autorent.db;Foreign Keys=True";
            var builder = new SqliteConnectionStringBuilder(cs);
            // относительный путь к файлу базы — от папки приложения
            if (!Path.IsPathRooted(builder.DataSource))
            {
                builder.DataSource = Path.Combine(env.ContentRootPath, builder.DataSource);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(builder.DataSource)!);
            _connectionString = builder.ToString();
        }

        /// <summary>Открытое подключение (закрывается в using вызывающего кода).</summary>
        public SqliteConnection Open()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>Создание команды с параметрами вида ("$name", value).</summary>
        public static SqliteCommand Command(SqliteConnection connection, string sql,
            params (string Name, object? Value)[] parameters)
        {
            SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var p in parameters)
            {
                command.Parameters.AddWithValue(p.Name, p.Value ?? DBNull.Value);
            }
            return command;
        }

        // --- безопасное чтение значений из SqliteDataReader ---
        public static string Str(IDataRecord r, string name) =>
            r[name] is DBNull ? "" : Convert.ToString(r[name]) ?? "";

        public static int Int(IDataRecord r, string name) =>
            r[name] is DBNull ? 0 : Convert.ToInt32(r[name]);

        public static decimal Dec(IDataRecord r, string name) =>
            r[name] is DBNull ? 0m : Convert.ToDecimal(r[name], System.Globalization.CultureInfo.InvariantCulture);

        public static bool Bool(IDataRecord r, string name) =>
            !(r[name] is DBNull) && Convert.ToInt64(r[name]) != 0;

        public static DateTime Date(IDataRecord r, string name) =>
            r[name] is DBNull
                ? DateTime.MinValue
                : DateTime.Parse(Convert.ToString(r[name])!, System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Дата в формате хранения ISO 8601 (сортируется как строка).</summary>
        public static string Iso(DateTime d) => d.ToString("yyyy-MM-dd");

        public static string IsoTime(DateTime d) => d.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
