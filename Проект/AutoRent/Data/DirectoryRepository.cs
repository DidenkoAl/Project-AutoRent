using AutoRent.Models;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>
    /// Справочники компании: пункты выдачи (Branches) и правила скидок (DiscountRules).
    /// </summary>
    public class DirectoryRepository
    {
        private readonly Db _db;

        public DirectoryRepository(Db db)
        {
            _db = db;
        }

        // ---------------- Пункты выдачи ----------------

        public List<Branch> GetBranches(bool onlyActive = false)
        {
            var list = new List<Branch>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection,
                "SELECT * FROM Branches" + (onlyActive ? " WHERE IsActive = 1" : "") + " ORDER BY Id;");
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Branch
                {
                    Id = Db.Int(r, "Id"),
                    Name = Db.Str(r, "Name"),
                    Address = Db.Str(r, "Address"),
                    Phone = Db.Str(r, "Phone"),
                    WorkHours = Db.Str(r, "WorkHours"),
                    IsActive = Db.Bool(r, "IsActive")
                });
            }
            return list;
        }

        /// <summary>Добавление пункта; false — если пункт с таким названием уже есть.</summary>
        public bool AddBranch(Branch branch)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                INSERT OR IGNORE INTO Branches (Name, Address, Phone, WorkHours, IsActive)
                VALUES ($n, $a, $p, $h, 1);",
                ("$n", branch.Name.Trim()), ("$a", branch.Address.Trim()), ("$p", branch.Phone?.Trim() ?? ""),
                ("$h", branch.WorkHours?.Trim() ?? ""));
            return cmd.ExecuteNonQuery() == 1;
        }

        /// <summary>
        /// Пункт не удаляется (на него ссылаются бронирования), а закрывается:
        /// закрытый пункт нельзя выбрать в новой брони.
        /// </summary>
        public void SetBranchActive(int id, bool active)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "UPDATE Branches SET IsActive = $a WHERE Id = $id;",
                ("$a", active), ("$id", id));
            cmd.ExecuteNonQuery();
        }

        // ---------------- Правила скидок ----------------

        public List<DiscountRule> GetDiscountRules()
        {
            using SqliteConnection connection = _db.Open();
            return LoadRules(connection, null);
        }

        /// <summary>Чтение правил скидок в рамках уже открытого подключения (и транзакции).</summary>
        public static List<DiscountRule> LoadRules(SqliteConnection connection, SqliteTransaction? tx)
        {
            var list = new List<DiscountRule>();
            using var cmd = Db.Command(connection, "SELECT Id, MinDays, Percent FROM DiscountRules ORDER BY MinDays;");
            cmd.Transaction = tx;
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DiscountRule { Id = Db.Int(r, "Id"), MinDays = Db.Int(r, "MinDays"), Percent = Db.Dec(r, "Percent") });
            }
            return list;
        }

        /// <summary>
        /// Добавление или изменение правила для порога MinDays (UPSERT по уникальному полю).
        /// Новые цены действуют только для новых броней: в оформленных сумма уже зафиксирована.
        /// </summary>
        public void SaveDiscountRule(int minDays, decimal percent)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                INSERT INTO DiscountRules (MinDays, Percent) VALUES ($d, $p)
                ON CONFLICT (MinDays) DO UPDATE SET Percent = excluded.Percent;",
                ("$d", minDays), ("$p", (double)percent));
            cmd.ExecuteNonQuery();
        }

        public void DeleteDiscountRule(int id)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "DELETE FROM DiscountRules WHERE Id = $id;", ("$id", id));
            cmd.ExecuteNonQuery();
        }
    }
}
