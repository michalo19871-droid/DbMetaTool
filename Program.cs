using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using FirebirdSql.Data.FirebirdClient;

namespace DbMetaTool
{
    public static class Program
    {
        // Przykładowe wywołania:
        // DbMetaTool build-db --db-dir "C:\db\fb5" --scripts-dir "C:\scripts"
        // DbMetaTool export-scripts --connection-string "..." --output-dir "C:\out"
        // DbMetaTool update-db --connection-string "..." --scripts-dir "C:\scripts"
        public static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Użycie:");
                Console.WriteLine("  build-db --db-dir <ścieżka> --scripts-dir <ścieżka>");
                Console.WriteLine("  export-scripts --connection-string <connStr> --output-dir <ścieżka>");
                Console.WriteLine("  update-db --connection-string <connStr> --scripts-dir <ścieżka>");
                return 1;
            }

            try
            {
                var command = args[0].ToLowerInvariant();

                switch (command)
                {
                    case "build-db":
                        {
                            string dbDir = GetArgValue(args, "--db-dir");
                            string scriptsDir = GetArgValue(args, "--scripts-dir");

                            BuildDatabase(dbDir, scriptsDir);
                            Console.WriteLine("Baza danych została zbudowana pomyślnie.");
                            return 0;
                        }

                    case "export-scripts":
                        {
                            string connStr = GetArgValue(args, "--connection-string");
                            string outputDir = GetArgValue(args, "--output-dir");

                            ExportScripts(connStr, outputDir);
                            Console.WriteLine("Skrypty zostały wyeksportowane pomyślnie.");
                            return 0;
                        }

                    case "update-db":
                        {
                            string connStr = GetArgValue(args, "--connection-string");
                            string scriptsDir = GetArgValue(args, "--scripts-dir");

                            UpdateDatabase(connStr, scriptsDir);
                            Console.WriteLine("Baza danych została zaktualizowana pomyślnie.");
                            return 0;
                        }

                    default:
                        Console.WriteLine($"Nieznane polecenie: {command}");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Błąd: " + ex.Message);
                return -1;
            }
        }

        private static string GetArgValue(string[] args, string name)
        {
            int idx = Array.IndexOf(args, name);
            if (idx == -1 || idx + 1 >= args.Length)
                throw new ArgumentException($"Brak wymaganego parametru {name}");
            return args[idx + 1];
        }

        /// <summary>
        /// Buduje nową bazę danych Firebird 5.0 na podstawie skryptów.
        /// </summary>
        public static void BuildDatabase(string databaseDirectory, string scriptsDirectory)
        {
            // TODO:
            // 1) Utwórz pustą bazę danych FB 5.0 w katalogu databaseDirectory.
            // 2) Wczytaj i wykonaj kolejno skrypty z katalogu scriptsDirectory
            //    (tylko domeny, tabele, procedury).
            // 3) Obsłuż błędy i wyświetl raport.
            if (!Directory.Exists(databaseDirectory))
            {
                Directory.CreateDirectory(databaseDirectory);
            }

            if (!Directory.Exists(scriptsDirectory))
            {
                throw new DirectoryNotFoundException("Brak katalogu scriptDirectory!");
            }

            string dbPath = Path.Combine(databaseDirectory, "database.fdb");

            var connectionBuilder = new FbConnectionStringBuilder
            {
                UserID = "SYSDBA",
                Password = "masterkey",
                ServerType = FbServerType.Embedded,
                Database = dbPath
            };

            FbConnection.CreateDatabase(cs.ToString(), 16384, true, true);

            Console.WriteLine($"Utworzono bazę danych: {dbPath}");

            using (var connection = new FbConnection(connectionBuilder.ToString()))
            {
                connection.Open();
            }

            var scripts = Directory.GetFiles(scriptsDirectory, "*.sql").OrderBy(s => s);

            foreach (var scriptPath in scripts)
            {
                Console.WriteLine($"Wykonywanie: {Path.GetFileName(scriptPath)}");

                string sql = File.ReadAllText(scriptPath);

                using (var cmd = new FbCommand(sql, connection)
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Generuje skrypty metadanych z istniejącej bazy danych Firebird 5.0.
        /// </summary>
        public static void ExportScripts(string connectionString, string outputDirectory)
        {
            // TODO:
            // 1) Połącz się z bazą danych przy użyciu connectionString.
            // 2) Pobierz metadane domen, tabel (z kolumnami) i procedur.
            // 3) Wygeneruj pliki .sql / .json / .txt w outputDirectory.
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            using (var connection = new FbConnection(connectionString))
            {
                connection.Open();
            }

            // Domeny
            File.WriteAllText(
                Path.Combine(outputDirectory, "domains.sql"), 
                ExportDomains(connection)
            );

            // Tabele
            File.WriteAllText(
                Path.Combine(outputDirectory, "tables.sql"),
                ExportTables(connection)
            );

            // Procedury
            File.WriteAllText(
                Path.Combine(outputDirectory, "procedures.sql"),
                ExportProcedures(connection)
            );
        }

        /// <summary>
        /// Aktualizuje istniejącą bazę danych Firebird 5.0 na podstawie skryptów.
        /// </summary>
        public static void UpdateDatabase(string connectionString, string scriptsDirectory)
        {
            // TODO:
            // 1) Połącz się z bazą danych przy użyciu connectionString.
            // 2) Wykonaj skrypty z katalogu scriptsDirectory (tylko obsługiwane elementy).
            // 3) Zadbaj o poprawną kolejność i bezpieczeństwo zmian.
            if (!Directory.Exists(scriptsDirectory))
            {
                throw new DirectoryNotFoundException("Brak katalogu scriptDirectory!");
            }

            using (var connection = new FbConnection(connectionString))
            {
                connection.Open();
            }

            var scripts = Directory.GetFiles(scriptsDirectory, "*.sql")
                                   .OrderBy(f => f);

            foreach (var scriptPath in scripts)
            {
                Console.WriteLine("Wykonywanie: " + Path.GetFileName(scriptPath));

                string sql = File.ReadAllText(scriptPath);

                using var cmd = new FbCommand(sql, connection);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
