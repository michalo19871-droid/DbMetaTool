# DbMetaTool

Narzędzie CLI do zarządzania metadanymi baz danych Firebird 5.0

DbMetaTool to lekkie i szybkie narzędzie konsolowe umożliwiające:
- budowanie nowej bazy danych Firebird 5.0 z plików skryptów SQL,
- eksportowanie metadanych (domen, tabel, procedur) z istniejącej bazy,
- aktualizowanie struktury bazy na podstawie przygotowanych skryptów.

## Funkkcje

### Build database
Tworzenie pustej bazy Firebird i wykonywanie skryptów startowych z katalogu.

### Export scripts
Eksport metadanych do plików `.sql` (domeny, tabele, procedury).

### Update database
Wykonywanie skryptów migracyjnych w zadanej kolejności.

## Wymagania
- .NET 6+ lub .NET 8
- Firebird 5.0 (Embedded lub Server)
- Pakiet NuGet: FirebirdSql.Data.FirebirdClient

## Użycie
1. Build database - tworzy nową bazę Firebird i wykonuje wszystkie skrypty .sql:
DbMetaTool build-db --db-dir "C:\db\fb5" --scripts-dir "C:\scripts"

2. Exports scripts - Eksportuje domeny, tabele i procedury z istniejącej bazy:
DbMetaTool export-scripts --connection-string "User=SYSDBA;Password=masterkey;Database=C:\db\fb5\database.fdb;ServerType=Embedded" --output-dir "C:\export"

W katalogu output-dir zostaną wygenerowane pliki:
domains.sql
tables.sql
procedures.sql

3. Update database - Wykonuje skrypty migracyjne:
DbMetaTool update-db --connection-string "..." --scripts-dir "C:\scripts"

Kolejność wykonywania skryptów zależy od nazw plików (sortowanie alfabetyczne).

Przykładowy connection string (Embedded):
User=SYSDBA;
Password=masterkey;
Database=C:\db\fb5\database.fdb;
ServerType=Embedded;

Struktura projektu:
DbMetaTool/
 ├─ Program.cs
 ├─ scripts/
 │    ├─ 001_domains.sql
 │    ├─ 002_tables.sql
 │    └─ 003_procedures.sql
 └─ README.md




