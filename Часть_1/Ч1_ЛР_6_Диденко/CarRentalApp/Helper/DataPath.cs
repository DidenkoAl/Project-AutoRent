using System;
using System.IO;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Определение места хранения json-данных. В методичке путь задан абсолютным
    /// (C:\Users\...\DataModels\RoleData.json). Здесь путь ищется автоматически:
    /// сначала папка DataModels проекта (чтобы изменения сохранялись в исходных файлах),
    /// затем копия рядом с программой.
    /// </summary>
    public static class DataPath
    {
        public static string Get(string fileName)
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            // bin/Debug/net8.0 -> подняться до папки проекта (где лежит .csproj)
            for (int i = 0; i < 5 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "DataModels", fileName);
                if (File.Exists(candidate) && Directory.GetFiles(dir.FullName, "*.csproj").Length > 0)
                {
                    return candidate;
                }
                dir = dir.Parent;
            }
            return Path.Combine(AppContext.BaseDirectory, "DataModels", fileName);
        }
    }
}
