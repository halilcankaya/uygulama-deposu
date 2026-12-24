
using System;
using System.IO;
using System.Data.SQLite;

namespace UygulamaDeposu.Data.Database
{
    public static class DatabaseManager
    {
        private const int CurrentSchemaVersion = 3;

        // Ana dizinler
        public static string RootDirectory { get; private set; }
        public static string DatabaseDirectory { get; private set; }
        public static string DatabasePath { get; private set; }

        // Görsel dizinleri
        public static string ImagesDirectory { get; private set; }
        public static string ApplicationImagesDirectory { get; private set; }
        public static string WindowsImagesDirectory { get; private set; }

        // Klasör yollarını hazırla
        static DatabaseManager()
        {
            RootDirectory = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "UygulamaDeposu"
            );

            DatabaseDirectory = Path.Combine(
                RootDirectory,
                "Data"
            );

            DatabasePath = Path.Combine(
                DatabaseDirectory,
                "UygulamaDeposu.db"
            );

            ImagesDirectory = Path.Combine(
                RootDirectory,
                "Images"
            );

            ApplicationImagesDirectory = Path.Combine(
                ImagesDirectory,
                "Applications"
            );

            WindowsImagesDirectory = Path.Combine(
                ImagesDirectory,
                "Windows"
            );
        }

        // =========================================
        // VERİTABANINI OLUŞTUR VE GÜNCELLE
        // =========================================

        public static void Initialize()
        {
            Directory.CreateDirectory(DatabaseDirectory);
            Directory.CreateDirectory(ApplicationImagesDirectory);
            Directory.CreateDirectory(WindowsImagesDirectory);

            using (SQLiteConnection connection = OpenConnection())
            {
                // WAL modunu etkinleştir.
                using (SQLiteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA journal_mode = WAL;";
                    command.ExecuteScalar();
                }

                int schemaVersion = GetSchemaVersion(connection);

                // Daha yeni veritabanı sürümünü kontrol et.
                if (schemaVersion > CurrentSchemaVersion)
                {
                    throw new InvalidOperationException(
                        "Veritabanı sürümü uygulama sürümünden daha yeni."
                    );
                }

                // Yeni veritabanı oluştur.
                if (schemaVersion == 0)
                {
                    CreateSchemaVersion1(connection);
                    schemaVersion = 1;
                }

                // Veritabanını ikinci sürüme yükselt.
                if (schemaVersion == 1)
                {
                    MigrateToVersion2(connection);
                    schemaVersion = 2;
                }

                // Veritabanını üçüncü sürüme yükselt.
                if (schemaVersion == 2)
                {
                    MigrateToVersion3(connection);
                    schemaVersion = 3;
                }

                // Son sürüm kontrolü.
                if (schemaVersion != CurrentSchemaVersion)
                {
                    throw new InvalidOperationException(
                        "Veritabanı güncellemesi tamamlanamadı."
                    );
                }
            }
        }

        // =========================================
        // SQLITE BAĞLANTISI
        // =========================================

        public static SQLiteConnection OpenConnection()
        {
            Directory.CreateDirectory(DatabaseDirectory);

            string connectionString =
                "Data Source=\"" + DatabasePath +
                "\";Version=3;Pooling=True;";

            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            try
            {
                connection.Open();

                using (SQLiteCommand command = connection.CreateCommand())
                {
                    // Foreign Key desteği.
                    command.CommandText =
                        "PRAGMA foreign_keys = ON;";

                    command.ExecuteNonQuery();

                    // Kilitlenme bekleme süresi.
                    command.CommandText =
                        "PRAGMA busy_timeout = 5000;";

                    command.ExecuteNonQuery();

                    // Senkronizasyon modu.
                    command.CommandText =
                        "PRAGMA synchronous = NORMAL;";

                    command.ExecuteNonQuery();
                }

                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        // =========================================
        // VERİTABANI SÜRÜMÜNÜ OKU
        // =========================================

        private static int GetSchemaVersion(
            SQLiteConnection connection)
        {
            using (SQLiteCommand command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA user_version;";

                return Convert.ToInt32(
                    command.ExecuteScalar()
                );
            }
        }

        // =========================================
        // İLK VERİTABANI TABLOLARINI OLUŞTUR
        // ŞEMA SÜRÜMÜ 1
        // =========================================

        private static void CreateSchemaVersion1(
            SQLiteConnection connection)
        {
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                // Applications tablosu.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE TABLE IF NOT EXISTS Applications
                    (
                        ApplicationId INTEGER PRIMARY KEY AUTOINCREMENT,

                        Name TEXT NOT NULL COLLATE NOCASE UNIQUE,

                        InstallMethod TEXT NOT NULL
                            CHECK (InstallMethod IN ('Winget', 'Browser')),

                        WingetId TEXT NULL,

                        DownloadUrl TEXT NULL,

                        LogoFileName TEXT NOT NULL,

                        IsEnabled INTEGER NOT NULL DEFAULT 1
                            CHECK (IsEnabled IN (0, 1)),

                        IsBuiltIn INTEGER NOT NULL DEFAULT 0
                            CHECK (IsBuiltIn IN (0, 1)),

                        CreatedAtUtc TEXT NOT NULL
                            DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now')),

                        UpdatedAtUtc TEXT NOT NULL
                            DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now')),

                        CHECK
                        (
                            (
                                InstallMethod = 'Winget'
                                AND length(trim(ifnull(WingetId, ''))) > 0
                                AND DownloadUrl IS NULL
                            )
                            OR
                            (
                                InstallMethod = 'Browser'
                                AND length(trim(ifnull(DownloadUrl, ''))) > 0
                                AND WingetId IS NULL
                            )
                        )
                    );
                ");

                // Winget kimliği benzersiz olmalı.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE UNIQUE INDEX IF NOT EXISTS
                    IX_Applications_WingetId
                    ON Applications(WingetId)
                    WHERE InstallMethod = 'Winget';
                ");

                // İndirme bağlantısı benzersiz olmalı.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE UNIQUE INDEX IF NOT EXISTS
                    IX_Applications_DownloadUrl
                    ON Applications(DownloadUrl)
                    WHERE InstallMethod = 'Browser';
                ");

                // WindowsVersions tablosu.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE TABLE IF NOT EXISTS WindowsVersions
                    (
                        WindowsVersionId INTEGER PRIMARY KEY AUTOINCREMENT,

                        Name TEXT NOT NULL COLLATE NOCASE UNIQUE,

                        DownloadUrl TEXT NOT NULL,

                        LogoFileName TEXT NOT NULL,

                        IsEnabled INTEGER NOT NULL DEFAULT 1
                            CHECK (IsEnabled IN (0, 1)),

                        IsBuiltIn INTEGER NOT NULL DEFAULT 0
                            CHECK (IsBuiltIn IN (0, 1)),

                        CreatedAtUtc TEXT NOT NULL
                            DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now')),

                        UpdatedAtUtc TEXT NOT NULL
                            DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
                    );
                ");

                // LocalSettings tablosu.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE TABLE IF NOT EXISTS LocalSettings
                    (
                        SettingKey TEXT PRIMARY KEY COLLATE NOCASE,

                        SettingValue TEXT NULL,

                        UpdatedAtUtc TEXT NOT NULL
                            DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
                    );
                ");

                // ActivityHistory tablosu.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE TABLE IF NOT EXISTS ActivityHistory
                    (
                        HistoryId INTEGER PRIMARY KEY AUTOINCREMENT,

                        ItemType TEXT NOT NULL,

                        ItemName TEXT NOT NULL,

                        ActionType TEXT NOT NULL,

                        Status TEXT NOT NULL,

                        Details TEXT NULL,

                        CreatedAtUtc TEXT NOT NULL
                            DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
                    );
                ");

                // Geçmiş indeksi.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE INDEX IF NOT EXISTS
                    IX_ActivityHistory_CreatedAtUtc
                    ON ActivityHistory(CreatedAtUtc);
                ");

                // İlk sürüm numarası.
                ExecuteNonQuery(
                    connection,
                    transaction,
                    "PRAGMA user_version = 1;"
                );

                transaction.Commit();
            }
        }

        // =========================================
        // VERİTABANI GÜNCELLEMESİ
        // ŞEMA SÜRÜMÜ 2
        // =========================================

        private static void MigrateToVersion2(
            SQLiteConnection connection)
        {
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                // Windows destek durumu.
                ExecuteNonQuery(connection, transaction, @"
                    ALTER TABLE WindowsVersions
                    ADD COLUMN IsSupported INTEGER NOT NULL DEFAULT 1
                    CHECK (IsSupported IN (0, 1));
                ");

                // Windows açıklaması.
                ExecuteNonQuery(connection, transaction, @"
                    ALTER TABLE WindowsVersions
                    ADD COLUMN Description TEXT NULL;
                ");

                // ESU ve diğer destek notları.
                ExecuteNonQuery(connection, transaction, @"
                    ALTER TABLE WindowsVersions
                    ADD COLUMN SupportNote TEXT NULL;
                ");

                // Şema sürümünü güncelle.
                ExecuteNonQuery(
                    connection,
                    transaction,
                    "PRAGMA user_version = 2;"
                );

                transaction.Commit();
            }
        }

        // =========================================
        // VERİTABANI GÜNCELLEMESİ
        // ŞEMA SÜRÜMÜ 3
        // =========================================

        private static void MigrateToVersion3(
            SQLiteConnection connection)
        {
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                // Uygulama kategorisi.
                // Önceden eklenmiş kayıtlar "Diğer" kategorisine atanır.
                ExecuteNonQuery(connection, transaction, @"
                    ALTER TABLE Applications
                    ADD COLUMN Category TEXT NOT NULL DEFAULT 'Diğer';
                ");

                // Uygulama açıklaması.
                ExecuteNonQuery(connection, transaction, @"
                    ALTER TABLE Applications
                    ADD COLUMN Description TEXT NULL;
                ");

                // Kategori aramalarını hızlandıran indeks.
                ExecuteNonQuery(connection, transaction, @"
                    CREATE INDEX IF NOT EXISTS
                    IX_Applications_Category
                    ON Applications(Category);
                ");

                // Şema sürümünü güncelle.
                ExecuteNonQuery(
                    connection,
                    transaction,
                    "PRAGMA user_version = 3;"
                );

                transaction.Commit();
            }
        }

        // =========================================
        // SQL KOMUTLARINI TRANSACTION İÇİNDE ÇALIŞTIR
        // =========================================

        private static void ExecuteNonQuery(
            SQLiteConnection connection,
            SQLiteTransaction transaction,
            string sql)
        {
            using (SQLiteCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.Transaction = transaction;

                command.ExecuteNonQuery();
            }
        }

        // =========================================
        // SQLITE MOTOR SÜRÜMÜ
        // =========================================

        public static string GetSQLiteVersion()
        {
            using (SQLiteConnection connection = OpenConnection())
            {
                using (SQLiteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT sqlite_version();";

                    return Convert.ToString(
                        command.ExecuteScalar()
                    );
                }
            }
        }
    }
}
