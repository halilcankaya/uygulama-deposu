
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

using UygulamaDeposu.Data.Database;

namespace UygulamaDeposu.Data.Repositories
{
    public class ApplicationsRepository
    {
        // =========================================
        // TÜM UYGULAMALARI GETİR
        // =========================================

        public List<ApplicationItem> GetAll(
            bool includeDisabled = false)
        {
            return Search(
                null,
                null,
                null,
                includeDisabled
            );
        }

        // =========================================
        // AKTİF UYGULAMALARI GETİR
        // =========================================

        public List<ApplicationItem> GetEnabled()
        {
            return Search(
                null,
                null,
                true,
                false
            );
        }

        // =========================================
        // DEVRE DIŞI UYGULAMALARI GETİR
        // =========================================

        public List<ApplicationItem> GetDisabled()
        {
            return Search(
                null,
                null,
                false,
                true
            );
        }

        // =========================================
        // UYGULAMALARDA ARAMA VE FİLTRELEME
        // =========================================

        public List<ApplicationItem> Search(
            string searchText,
            string category = null,
            bool? isEnabled = null,
            bool includeDisabled = false)
        {
            List<ApplicationItem> applications =
                new List<ApplicationItem>();

            string searchPattern =
                string.IsNullOrWhiteSpace(searchText)
                    ? ""
                    : "%" + searchText.Trim() + "%";

            const string sql = @"
                SELECT
                    ApplicationId,
                    Name,
                    Category,
                    Description,
                    InstallMethod,
                    WingetId,
                    DownloadUrl,
                    LogoFileName,
                    IsEnabled,
                    IsBuiltIn,
                    CreatedAtUtc,
                    UpdatedAtUtc
                FROM Applications
                WHERE
                    (
                        @IncludeDisabled = 1
                        OR IsEnabled = 1
                    )
                    AND
                    (
                        @IsEnabled IS NULL
                        OR IsEnabled = @IsEnabled
                    )
                    AND
                    (
                        @Category IS NULL
                        OR Category = @Category COLLATE NOCASE
                    )
                    AND
                    (
                        @SearchPattern = ''
                        OR Name LIKE @SearchPattern
                        OR Category LIKE @SearchPattern
                        OR Description LIKE @SearchPattern
                        OR WingetId LIKE @SearchPattern
                    )
                ORDER BY
                    Category COLLATE NOCASE,
                    Name COLLATE NOCASE;
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@IncludeDisabled",
                        includeDisabled ? 1 : 0
                    );

                    command.Parameters.AddWithValue(
                        "@IsEnabled",
                        isEnabled.HasValue
                            ? (object)(isEnabled.Value ? 1 : 0)
                            : DBNull.Value
                    );

                    command.Parameters.AddWithValue(
                        "@Category",
                        string.IsNullOrWhiteSpace(category)
                            ? (object)DBNull.Value
                            : category.Trim()
                    );

                    command.Parameters.AddWithValue(
                        "@SearchPattern",
                        searchPattern
                    );

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            applications.Add(
                                ReadApplication(reader)
                            );
                        }
                    }
                }
            }

            return applications;
        }

        // =========================================
        // KATEGORİLERİ GETİR
        // =========================================

        public List<string> GetCategories(
            bool includeDisabled = false)
        {
            List<string> categories =
                new List<string>();

            const string sql = @"
                SELECT DISTINCT Category
                FROM Applications
                WHERE
                    (@IncludeDisabled = 1 OR IsEnabled = 1)
                    AND Category IS NOT NULL
                    AND trim(Category) <> ''
                ORDER BY Category COLLATE NOCASE;
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@IncludeDisabled",
                        includeDisabled ? 1 : 0
                    );

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(
                                Convert.ToString(reader["Category"])
                            );
                        }
                    }
                }
            }

            return categories;
        }

        // =========================================
        // ID İLE UYGULAMA GETİR
        // =========================================

        public ApplicationItem GetById(long applicationId)
        {
            const string sql = @"
                SELECT
                    ApplicationId,
                    Name,
                    Category,
                    Description,
                    InstallMethod,
                    WingetId,
                    DownloadUrl,
                    LogoFileName,
                    IsEnabled,
                    IsBuiltIn,
                    CreatedAtUtc,
                    UpdatedAtUtc
                FROM Applications
                WHERE ApplicationId = @ApplicationId;
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@ApplicationId",
                        applicationId
                    );

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return ReadApplication(reader);
                        }
                    }
                }
            }

            return null;
        }

        // =========================================
        // YENİ UYGULAMA EKLE
        // =========================================

        public long Add(ApplicationItem item)
        {
            ValidateApplication(item);

            if (ExistsByName(item.Name))
            {
                throw new InvalidOperationException(
                    "Bu isimde bir uygulama zaten kayıtlı."
                );
            }

            if (item.InstallMethod == "Winget" &&
                ExistsByWingetId(item.WingetId))
            {
                throw new InvalidOperationException(
                    "Bu Winget kimliği zaten kayıtlı."
                );
            }

            if (item.InstallMethod == "Browser" &&
                ExistsByDownloadUrl(item.DownloadUrl))
            {
                throw new InvalidOperationException(
                    "Bu indirme bağlantısı zaten kayıtlı."
                );
            }

            const string sql = @"
                INSERT INTO Applications
                (
                    Name,
                    Category,
                    Description,
                    InstallMethod,
                    WingetId,
                    DownloadUrl,
                    LogoFileName,
                    IsEnabled,
                    IsBuiltIn
                )
                VALUES
                (
                    @Name,
                    @Category,
                    @Description,
                    @InstallMethod,
                    @WingetId,
                    @DownloadUrl,
                    @LogoFileName,
                    @IsEnabled,
                    0
                );
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteTransaction transaction =
                    connection.BeginTransaction())
                {
                    using (SQLiteCommand command =
                        connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = sql;

                        AddParameters(command, item);

                        command.ExecuteNonQuery();
                    }

                    long newId;

                    using (SQLiteCommand command =
                        connection.CreateCommand())
                    {
                        command.Transaction = transaction;

                        command.CommandText =
                            "SELECT last_insert_rowid();";

                        newId = Convert.ToInt64(
                            command.ExecuteScalar()
                        );
                    }

                    transaction.Commit();

                    return newId;
                }
            }
        }

        // =========================================
        // UYGULAMA DÜZENLE
        // =========================================

        public void Update(ApplicationItem item)
        {
            ValidateApplication(item);

            if (item.ApplicationId <= 0)
            {
                throw new ArgumentException(
                    "Geçersiz uygulama ID değeri."
                );
            }

            if (ExistsByName(
                item.Name,
                item.ApplicationId))
            {
                throw new InvalidOperationException(
                    "Bu isimde başka bir uygulama zaten kayıtlı."
                );
            }

            if (item.InstallMethod == "Winget" &&
                ExistsByWingetId(
                    item.WingetId,
                    item.ApplicationId))
            {
                throw new InvalidOperationException(
                    "Bu Winget kimliği başka bir uygulamada kullanılıyor."
                );
            }

            if (item.InstallMethod == "Browser" &&
                ExistsByDownloadUrl(
                    item.DownloadUrl,
                    item.ApplicationId))
            {
                throw new InvalidOperationException(
                    "Bu indirme bağlantısı başka bir uygulamada kullanılıyor."
                );
            }

            const string sql = @"
                UPDATE Applications
                SET
                    Name = @Name,
                    Category = @Category,
                    Description = @Description,
                    InstallMethod = @InstallMethod,
                    WingetId = @WingetId,
                    DownloadUrl = @DownloadUrl,
                    LogoFileName = @LogoFileName,
                    IsEnabled = @IsEnabled,
                    UpdatedAtUtc =
                        strftime('%Y-%m-%dT%H:%M:%fZ','now')
                WHERE ApplicationId = @ApplicationId;
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    AddParameters(command, item);

                    command.Parameters.AddWithValue(
                        "@ApplicationId",
                        item.ApplicationId
                    );

                    int affectedRows =
                        command.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        throw new KeyNotFoundException(
                            "Düzenlenecek uygulama bulunamadı."
                        );
                    }
                }
            }
        }

        // =========================================
        // UYGULAMA SİL
        // =========================================

        public void Delete(long applicationId)
        {
            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteTransaction transaction =
                    connection.BeginTransaction())
                {
                    bool isBuiltIn;

                    using (SQLiteCommand command =
                        connection.CreateCommand())
                    {
                        command.Transaction = transaction;

                        command.CommandText = @"
                            SELECT IsBuiltIn
                            FROM Applications
                            WHERE ApplicationId = @Id;
                        ";

                        command.Parameters.AddWithValue(
                            "@Id",
                            applicationId
                        );

                        object result =
                            command.ExecuteScalar();

                        if (result == null ||
                            result == DBNull.Value)
                        {
                            throw new KeyNotFoundException(
                                "Silinecek uygulama bulunamadı."
                            );
                        }

                        isBuiltIn =
                            Convert.ToInt32(result) == 1;
                    }

                    if (isBuiltIn)
                    {
                        throw new InvalidOperationException(
                            "Uygulamanın yerleşik kaydı silinemez."
                        );
                    }

                    using (SQLiteCommand command =
                        connection.CreateCommand())
                    {
                        command.Transaction = transaction;

                        command.CommandText = @"
                            DELETE FROM Applications
                            WHERE ApplicationId = @Id;
                        ";

                        command.Parameters.AddWithValue(
                            "@Id",
                            applicationId
                        );

                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        // =========================================
        // UYGULAMAYI ETKİNLEŞTİR / DEVRE DIŞI BIRAK
        // =========================================

        public void SetEnabled(
            long applicationId,
            bool isEnabled)
        {
            const string sql = @"
                UPDATE Applications
                SET
                    IsEnabled = @IsEnabled,
                    UpdatedAtUtc =
                        strftime('%Y-%m-%dT%H:%M:%fZ','now')
                WHERE ApplicationId = @ApplicationId;
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@IsEnabled",
                        isEnabled ? 1 : 0
                    );

                    command.Parameters.AddWithValue(
                        "@ApplicationId",
                        applicationId
                    );

                    int affectedRows =
                        command.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        throw new KeyNotFoundException(
                            "Uygulama bulunamadı."
                        );
                    }
                }
            }
        }

        // =========================================
        // AYNI UYGULAMA ADI VAR MI?
        // =========================================

        public bool ExistsByName(
            string name,
            long? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            const string sql = @"
                SELECT COUNT(1)
                FROM Applications
                WHERE Name = @Name COLLATE NOCASE
                AND
                (
                    @ExcludeId IS NULL
                    OR ApplicationId <> @ExcludeId
                );
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@Name",
                        name.Trim()
                    );

                    command.Parameters.AddWithValue(
                        "@ExcludeId",
                        excludeId.HasValue
                            ? (object)excludeId.Value
                            : DBNull.Value
                    );

                    return Convert.ToInt32(
                        command.ExecuteScalar()
                    ) > 0;
                }
            }
        }

        // =========================================
        // AYNI WINGET KİMLİĞİ VAR MI?
        // =========================================

        public bool ExistsByWingetId(
            string wingetId,
            long? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(wingetId))
                return false;

            const string sql = @"
                SELECT COUNT(1)
                FROM Applications
                WHERE InstallMethod = 'Winget'
                AND WingetId = @WingetId
                AND
                (
                    @ExcludeId IS NULL
                    OR ApplicationId <> @ExcludeId
                );
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@WingetId",
                        wingetId.Trim()
                    );

                    command.Parameters.AddWithValue(
                        "@ExcludeId",
                        excludeId.HasValue
                            ? (object)excludeId.Value
                            : DBNull.Value
                    );

                    return Convert.ToInt32(
                        command.ExecuteScalar()
                    ) > 0;
                }
            }
        }

        // =========================================
        // AYNI İNDİRME BAĞLANTISI VAR MI?
        // =========================================

        public bool ExistsByDownloadUrl(
            string downloadUrl,
            long? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(downloadUrl))
                return false;

            const string sql = @"
                SELECT COUNT(1)
                FROM Applications
                WHERE InstallMethod = 'Browser'
                AND DownloadUrl = @DownloadUrl
                AND
                (
                    @ExcludeId IS NULL
                    OR ApplicationId <> @ExcludeId
                );
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@DownloadUrl",
                        downloadUrl.Trim()
                    );

                    command.Parameters.AddWithValue(
                        "@ExcludeId",
                        excludeId.HasValue
                            ? (object)excludeId.Value
                            : DBNull.Value
                    );

                    return Convert.ToInt32(
                        command.ExecuteScalar()
                    ) > 0;
                }
            }
        }

        // =========================================
        // VERİTABANI KAYDINI NESNEYE DÖNÜŞTÜR
        // =========================================

        private ApplicationItem ReadApplication(
            SQLiteDataReader reader)
        {
            return new ApplicationItem
            {
                ApplicationId =
                    Convert.ToInt64(reader["ApplicationId"]),

                Name =
                    Convert.ToString(reader["Name"]),

                Category =
                    Convert.ToString(reader["Category"]),

                Description =
                    reader["Description"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["Description"]),

                InstallMethod =
                    Convert.ToString(reader["InstallMethod"]),

                WingetId =
                    reader["WingetId"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["WingetId"]),

                DownloadUrl =
                    reader["DownloadUrl"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["DownloadUrl"]),

                LogoFileName =
                    Convert.ToString(reader["LogoFileName"]),

                IsEnabled =
                    Convert.ToInt32(reader["IsEnabled"]) == 1,

                IsBuiltIn =
                    Convert.ToInt32(reader["IsBuiltIn"]) == 1,

                CreatedAtUtc =
                    Convert.ToString(reader["CreatedAtUtc"]),

                UpdatedAtUtc =
                    Convert.ToString(reader["UpdatedAtUtc"])
            };
        }

        // =========================================
        // SQL PARAMETRELERİNİ EKLE
        // =========================================

        private void AddParameters(
            SQLiteCommand command,
            ApplicationItem item)
        {
            command.Parameters.AddWithValue(
                "@Name",
                item.Name.Trim()
            );

            command.Parameters.AddWithValue(
                "@Category",
                item.Category.Trim()
            );

            command.Parameters.AddWithValue(
                "@Description",
                string.IsNullOrWhiteSpace(item.Description)
                    ? (object)DBNull.Value
                    : item.Description.Trim()
            );

            command.Parameters.AddWithValue(
                "@InstallMethod",
                item.InstallMethod
            );

            command.Parameters.AddWithValue(
                "@WingetId",
                string.IsNullOrWhiteSpace(item.WingetId)
                    ? (object)DBNull.Value
                    : item.WingetId.Trim()
            );

            command.Parameters.AddWithValue(
                "@DownloadUrl",
                string.IsNullOrWhiteSpace(item.DownloadUrl)
                    ? (object)DBNull.Value
                    : item.DownloadUrl.Trim()
            );

            command.Parameters.AddWithValue(
                "@LogoFileName",
                item.LogoFileName.Trim()
            );

            command.Parameters.AddWithValue(
                "@IsEnabled",
                item.IsEnabled ? 1 : 0
            );
        }

        // =========================================
        // UYGULAMA BİLGİLERİNİ KONTROL ET
        // =========================================

        private void ValidateApplication(
            ApplicationItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new ArgumentException(
                    "Uygulama adı boş olamaz."
                );
            }

            if (string.IsNullOrWhiteSpace(item.Category))
            {
                throw new ArgumentException(
                    "Uygulama kategorisi boş olamaz."
                );
            }

            if (string.IsNullOrWhiteSpace(item.LogoFileName))
            {
                throw new ArgumentException(
                    "Uygulama logosu boş olamaz."
                );
            }

            string logoFileName =
                item.LogoFileName.Trim();

            if (Path.GetFileName(logoFileName) != logoFileName ||
                logoFileName.Contains("/") ||
                logoFileName.Contains("\\"))
            {
                throw new ArgumentException(
                    "LogoFileName yalnızca dosya adı içermelidir."
                );
            }

            if (item.InstallMethod != "Winget" &&
                item.InstallMethod != "Browser")
            {
                throw new ArgumentException(
                    "Geçersiz yükleme yöntemi. Winget veya Browser kullanın."
                );
            }

            if (item.InstallMethod == "Winget")
            {
                if (string.IsNullOrWhiteSpace(item.WingetId))
                {
                    throw new ArgumentException(
                        "Winget kimliği boş olamaz."
                    );
                }

                if (!string.IsNullOrWhiteSpace(item.DownloadUrl))
                {
                    throw new ArgumentException(
                        "Winget yükleme yönteminde indirme bağlantısı boş olmalıdır."
                    );
                }
            }

            if (item.InstallMethod == "Browser")
            {
                if (string.IsNullOrWhiteSpace(item.DownloadUrl))
                {
                    throw new ArgumentException(
                        "İndirme bağlantısı boş olamaz."
                    );
                }

                if (!string.IsNullOrWhiteSpace(item.WingetId))
                {
                    throw new ArgumentException(
                        "Tarayıcı yükleme yönteminde Winget kimliği boş olmalıdır."
                    );
                }

                Uri uri;

                if (!Uri.TryCreate(
                    item.DownloadUrl,
                    UriKind.Absolute,
                    out uri) ||
                    (uri.Scheme != Uri.UriSchemeHttp &&
                     uri.Scheme != Uri.UriSchemeHttps))
                {
                    throw new ArgumentException(
                        "Geçerli bir HTTP veya HTTPS bağlantısı girin."
                    );
                }
            }
        }
    }
}
