
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using UygulamaDeposu.Data.Database;

namespace UygulamaDeposu.Data.Repositories
{
    // Windows sürümü bilgilerini temsil eder.
    public class WindowsVersionItem
    {
        public long WindowsVersionId { get; set; }

        public string Name { get; set; }

        public string DownloadUrl { get; set; }

        public string LogoFileName { get; set; }

        public bool IsEnabled { get; set; }

        public bool IsBuiltIn { get; set; }

        public bool IsSupported { get; set; }

        public string Description { get; set; }

        public string SupportNote { get; set; }

        public string CreatedAtUtc { get; set; }

        public string UpdatedAtUtc { get; set; }

        public WindowsVersionItem()
        {
            IsEnabled = true;
            IsSupported = true;
            IsBuiltIn = false;
        }
    }

    public class WindowsRepository
    {
        // =========================================
        // WINDOWS SÜRÜMLERİNİ LİSTELE
        // =========================================

        public List<WindowsVersionItem> GetAll(
            bool includeDisabled = false)
        {
            return Search(null, null, includeDisabled);
        }

        // =========================================
        // DESTEKLENEN WINDOWS SÜRÜMLERİ
        // =========================================

        public List<WindowsVersionItem> GetSupported(
            bool includeDisabled = false)
        {
            return Search(null, true, includeDisabled);
        }

        // =========================================
        // DESTEKLENMEYEN WINDOWS SÜRÜMLERİ
        // =========================================

        public List<WindowsVersionItem> GetUnsupported(
            bool includeDisabled = false)
        {
            return Search(null, false, includeDisabled);
        }

        // =========================================
        // WINDOWS SÜRÜMLERİNDE ARAMA VE FİLTRELEME
        // =========================================

        public List<WindowsVersionItem> Search(
            string searchText,
            bool? isSupported = null,
            bool includeDisabled = false)
        {
            List<WindowsVersionItem> versions =
                new List<WindowsVersionItem>();

            string searchPattern =
                string.IsNullOrWhiteSpace(searchText)
                ? ""
                : "%" + searchText.Trim() + "%";

            string sql = @"
                SELECT
                    WindowsVersionId,
                    Name,
                    DownloadUrl,
                    LogoFileName,
                    IsEnabled,
                    IsBuiltIn,
                    IsSupported,
                    Description,
                    SupportNote,
                    CreatedAtUtc,
                    UpdatedAtUtc
                FROM WindowsVersions
                WHERE
                    (@IncludeDisabled = 1 OR IsEnabled = 1)
                    AND
                    (
                        @SearchPattern = ''
                        OR Name LIKE @SearchPattern
                        OR Description LIKE @SearchPattern
                        OR SupportNote LIKE @SearchPattern
                    )
                    AND
                    (
                        @IsSupported IS NULL
                        OR IsSupported = @IsSupported
                    )
                ORDER BY
                    IsSupported DESC,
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
                        "@SearchPattern",
                        searchPattern
                    );

                    command.Parameters.AddWithValue(
                        "@IsSupported",
                        isSupported.HasValue
                            ? (object)(isSupported.Value ? 1 : 0)
                            : DBNull.Value
                    );

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            versions.Add(ReadWindowsVersion(reader));
                        }
                    }
                }
            }

            return versions;
        }

        // =========================================
        // ID İLE WINDOWS SÜRÜMÜ GETİR
        // =========================================

        public WindowsVersionItem GetById(long windowsVersionId)
        {
            const string sql = @"
                SELECT
                    WindowsVersionId,
                    Name,
                    DownloadUrl,
                    LogoFileName,
                    IsEnabled,
                    IsBuiltIn,
                    IsSupported,
                    Description,
                    SupportNote,
                    CreatedAtUtc,
                    UpdatedAtUtc
                FROM WindowsVersions
                WHERE WindowsVersionId = @WindowsVersionId;
            ";

            using (SQLiteConnection connection =
                DatabaseManager.OpenConnection())
            {
                using (SQLiteCommand command =
                    connection.CreateCommand())
                {
                    command.CommandText = sql;

                    command.Parameters.AddWithValue(
                        "@WindowsVersionId",
                        windowsVersionId
                    );

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return ReadWindowsVersion(reader);
                        }
                    }
                }
            }

            return null;
        }

        // =========================================
        // WINDOWS SÜRÜMÜ EKLE
        // =========================================

        public long Add(WindowsVersionItem item)
        {
            ValidateWindowsVersion(item);

            if (ExistsByName(item.Name))
            {
                throw new InvalidOperationException(
                    "Bu Windows sürümü zaten kayıtlı."
                );
            }

            const string sql = @"
                INSERT INTO WindowsVersions
                (
                    Name,
                    DownloadUrl,
                    LogoFileName,
                    IsEnabled,
                    IsBuiltIn,
                    IsSupported,
                    Description,
                    SupportNote
                )
                VALUES
                (
                    @Name,
                    @DownloadUrl,
                    @LogoFileName,
                    @IsEnabled,
                    0,
                    @IsSupported,
                    @Description,
                    @SupportNote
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
        // WINDOWS SÜRÜMÜ DÜZENLE
        // =========================================

        public void Update(WindowsVersionItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            if (item.WindowsVersionId <= 0)
            {
                throw new ArgumentException(
                    "Geçersiz Windows sürümü ID değeri."
                );
            }

            ValidateWindowsVersion(item);

            if (ExistsByName(
                item.Name,
                item.WindowsVersionId))
            {
                throw new InvalidOperationException(
                    "Bu isimde başka bir Windows sürümü bulunuyor."
                );
            }

            const string sql = @"
                UPDATE WindowsVersions
                SET
                    Name = @Name,
                    DownloadUrl = @DownloadUrl,
                    LogoFileName = @LogoFileName,
                    IsEnabled = @IsEnabled,
                    IsSupported = @IsSupported,
                    Description = @Description,
                    SupportNote = @SupportNote,
                    UpdatedAtUtc =
                        strftime('%Y-%m-%dT%H:%M:%fZ','now')
                WHERE WindowsVersionId = @WindowsVersionId;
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
                        "@WindowsVersionId",
                        item.WindowsVersionId
                    );

                    int affectedRows = command.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        throw new KeyNotFoundException(
                            "Düzenlenecek Windows sürümü bulunamadı."
                        );
                    }
                }
            }
        }

        // =========================================
        // WINDOWS SÜRÜMÜ SİL
        // =========================================

        public void Delete(long windowsVersionId)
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
                            FROM WindowsVersions
                            WHERE WindowsVersionId = @Id;
                        ";

                        command.Parameters.AddWithValue(
                            "@Id",
                            windowsVersionId
                        );

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            throw new KeyNotFoundException(
                                "Silinecek Windows sürümü bulunamadı."
                            );
                        }

                        isBuiltIn =
                            Convert.ToInt32(result) == 1;
                    }

                    if (isBuiltIn)
                    {
                        throw new InvalidOperationException(
                            "Yerleşik Windows kayıtları silinemez."
                        );
                    }

                    using (SQLiteCommand command =
                        connection.CreateCommand())
                    {
                        command.Transaction = transaction;

                        command.CommandText = @"
                            DELETE FROM WindowsVersions
                            WHERE WindowsVersionId = @Id;
                        ";

                        command.Parameters.AddWithValue(
                            "@Id",
                            windowsVersionId
                        );

                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        // =========================================
        // WINDOWS SÜRÜMÜNÜ ETKİNLEŞTİR / DEVRE DIŞI BIRAK
        // =========================================

        public void SetEnabled(
            long windowsVersionId,
            bool isEnabled)
        {
            const string sql = @"
                UPDATE WindowsVersions
                SET
                    IsEnabled = @IsEnabled,
                    UpdatedAtUtc =
                        strftime('%Y-%m-%dT%H:%M:%fZ','now')
                WHERE WindowsVersionId = @Id;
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
                        "@Id",
                        windowsVersionId
                    );

                    int affectedRows = command.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        throw new KeyNotFoundException(
                            "Windows sürümü bulunamadı."
                        );
                    }
                }
            }
        }

        // =========================================
        // AYNI İSİMDE KAYIT VAR MI?
        // =========================================

        public bool ExistsByName(
            string name,
            long? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            const string sql = @"
                SELECT COUNT(1)
                FROM WindowsVersions
                WHERE Name = @Name COLLATE NOCASE
                AND
                (
                    @ExcludeId IS NULL
                    OR WindowsVersionId <> @ExcludeId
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
        // VERİTABANI KAYDINI NESNEYE DÖNÜŞTÜR
        // =========================================

        private WindowsVersionItem ReadWindowsVersion(
            SQLiteDataReader reader)
        {
            return new WindowsVersionItem
            {
                WindowsVersionId =
                    Convert.ToInt64(reader["WindowsVersionId"]),

                Name =
                    Convert.ToString(reader["Name"]),

                DownloadUrl =
                    Convert.ToString(reader["DownloadUrl"]),

                LogoFileName =
                    Convert.ToString(reader["LogoFileName"]),

                IsEnabled =
                    Convert.ToInt32(reader["IsEnabled"]) == 1,

                IsBuiltIn =
                    Convert.ToInt32(reader["IsBuiltIn"]) == 1,

                IsSupported =
                    Convert.ToInt32(reader["IsSupported"]) == 1,

                Description =
                    reader["Description"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["Description"]),

                SupportNote =
                    reader["SupportNote"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["SupportNote"]),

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
            WindowsVersionItem item)
        {
            command.Parameters.AddWithValue(
                "@Name",
                item.Name.Trim()
            );

            command.Parameters.AddWithValue(
                "@DownloadUrl",
                item.DownloadUrl.Trim()
            );

            command.Parameters.AddWithValue(
                "@LogoFileName",
                item.LogoFileName.Trim()
            );

            command.Parameters.AddWithValue(
                "@IsEnabled",
                item.IsEnabled ? 1 : 0
            );

            command.Parameters.AddWithValue(
                "@IsSupported",
                item.IsSupported ? 1 : 0
            );

            command.Parameters.AddWithValue(
                "@Description",
                string.IsNullOrWhiteSpace(item.Description)
                    ? (object)DBNull.Value
                    : item.Description.Trim()
            );

            command.Parameters.AddWithValue(
                "@SupportNote",
                string.IsNullOrWhiteSpace(item.SupportNote)
                    ? (object)DBNull.Value
                    : item.SupportNote.Trim()
            );
        }

        // =========================================
        // GİRİLEN BİLGİLERİ KONTROL ET
        // =========================================

        private void ValidateWindowsVersion(
            WindowsVersionItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new ArgumentException(
                    "Windows sürümünün adı boş olamaz."
                );
            }

            if (string.IsNullOrWhiteSpace(item.DownloadUrl))
            {
                throw new ArgumentException(
                    "İndirme bağlantısı boş olamaz."
                );
            }

            if (string.IsNullOrWhiteSpace(item.LogoFileName))
            {
                throw new ArgumentException(
                    "Windows logosunun dosya adı boş olamaz."
                );
            }

            if (Path.GetFileName(item.LogoFileName.Trim()) !=
                item.LogoFileName.Trim())
            {
                throw new ArgumentException(
                    "LogoFileName yalnızca dosya adı içermelidir."
                );
            }
        }
    }
}
