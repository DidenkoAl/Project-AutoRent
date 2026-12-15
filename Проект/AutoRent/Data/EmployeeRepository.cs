using AutoRent.Models;
using AutoRent.Services;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>
    /// Сотрудники с доступом к панели управления (таблица Employees).
    /// Пароли хранятся в виде хэша PBKDF2 с солью.
    /// </summary>
    public class EmployeeRepository
    {
        private readonly Db _db;

        public EmployeeRepository(Db db)
        {
            _db = db;
        }

        private static Employee Map(SqliteDataReader r) => new Employee
        {
            Id = Db.Int(r, "Id"),
            Login = Db.Str(r, "Login"),
            FullName = Db.Str(r, "FullName"),
            Role = Db.Str(r, "Role"),
            PasswordHash = Db.Str(r, "PasswordHash"),
            PasswordSalt = Db.Str(r, "PasswordSalt"),
            IsActive = Db.Bool(r, "IsActive"),
            CreatedAt = Db.Date(r, "CreatedAt")
        };

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "SELECT * FROM Employees ORDER BY IsActive DESC, FullName;");
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public Employee? GetByLogin(string login)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "SELECT * FROM Employees WHERE Login = $l;", ("$l", login.Trim()));
            using SqliteDataReader r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        /// <summary>Проверка логина и пароля. Возвращает сотрудника или null (неверные данные или доступ закрыт).</summary>
        public Employee? Authenticate(string login, string password)
        {
            Employee? e = GetByLogin(login ?? "");
            if (e == null)
            {
                // вычисляем хэш и для несуществующего логина, чтобы время ответа не выдавало, есть ли такой сотрудник
                PasswordHasher.Verify(password, "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=", "AAAAAAAAAAAAAAAAAAAAAA==");
                return null;
            }
            return e.IsActive && PasswordHasher.Verify(password, e.PasswordHash, e.PasswordSalt) ? e : null;
        }

        /// <summary>Добавление сотрудника; false — если логин занят.</summary>
        public bool Insert(Employee employee, string password)
        {
            (string hash, string salt) = PasswordHasher.Hash(password);
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                INSERT OR IGNORE INTO Employees (Login, FullName, Role, PasswordHash, PasswordSalt, IsActive, CreatedAt)
                VALUES ($l, $n, $r, $h, $s, 1, $t);",
                ("$l", employee.Login.Trim()), ("$n", employee.FullName.Trim()), ("$r", employee.Role),
                ("$h", hash), ("$s", salt), ("$t", Db.IsoTime(DateTime.Now)));
            return cmd.ExecuteNonQuery() == 1;
        }

        public void SetPassword(int id, string password)
        {
            (string hash, string salt) = PasswordHasher.Hash(password);
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "UPDATE Employees SET PasswordHash = $h, PasswordSalt = $s WHERE Id = $id;",
                ("$h", hash), ("$s", salt), ("$id", id));
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Сотрудник не удаляется (на него ссылается журнал статусов), а блокируется.
        /// </summary>
        public void SetActive(int id, bool active)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "UPDATE Employees SET IsActive = $a WHERE Id = $id;", ("$a", active), ("$id", id));
            cmd.ExecuteNonQuery();
        }

        /// <summary>Число активных администраторов — последнего нельзя заблокировать.</summary>
        public int CountActiveAdmins()
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "SELECT COUNT(*) FROM Employees WHERE IsActive = 1 AND Role = $r;",
                ("$r", EmployeeRole.Admin));
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }
    }
}
