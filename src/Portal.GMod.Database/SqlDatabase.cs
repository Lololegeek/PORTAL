using System.Runtime.ExceptionServices;
using SQLitePCL;

namespace Portal.GMod.Database;

/// <summary>
/// An SQLite database in memory. Queries come from scripts, so they can neither open files nor use the processor and
/// the memory without limits.
/// </summary>
internal sealed class SqlDatabase : IDisposable
{
    private const int MaxPages = 16_384;
    private const int MaxValueBytes = 16 * 1024 * 1024;
    private const int StepsPerCharge = 1000;

    /// <summary>The pragmas that only read the description of tables.</summary>
    private static readonly HashSet<string> _allowedPragmas = new(StringComparer.OrdinalIgnoreCase)
    {
        "foreign_key_list", "index_info", "index_list", "table_info",
    };

    private readonly sqlite3 _connection;
    private readonly Action<long> _charge;
    private ExceptionDispatchInfo? _interruption;

    /// <summary>Opens an empty database.</summary>
    /// <param name="charge">Counts the work, and throws when a limit is reached.</param>
    public SqlDatabase(Action<long> charge)
    {
        _charge = charge;
        Batteries_V2.Init();
        Check(raw.sqlite3_open(":memory:", out _connection));
        Check(raw.sqlite3_exec(_connection, $"PRAGMA max_page_count = {MaxPages}; PRAGMA temp_store = MEMORY"));
        raw.sqlite3_limit(_connection, raw.SQLITE_LIMIT_ATTACHED, 0);
        raw.sqlite3_limit(_connection, raw.SQLITE_LIMIT_LENGTH, MaxValueBytes);
        raw.sqlite3_set_authorizer(_connection, (strdelegate_authorizer)Authorize, null);
        raw.sqlite3_progress_handler(_connection, StepsPerCharge, _ => Charge(), null);
    }

    /// <summary>Runs statements.</summary>
    /// <returns>The rows of all the statements.</returns>
    /// <exception cref="SqlFailureException">A statement failed. The previous ones were applied.</exception>
    public IReadOnlyList<SqlRow> Run(string query)
    {
        var rows = new List<SqlRow>();
        var remaining = query;
        while (!string.IsNullOrWhiteSpace(remaining))
        {
            Check(raw.sqlite3_prepare_v2(_connection, remaining, out var statement, out remaining));
            using (statement)
            {
                // A comment has no statement.
                if (!statement.IsInvalid)
                {
                    ReadRows(statement, rows);
                }
            }
        }

        return rows;
    }

    public void Dispose() => _connection.Dispose();

    private static string ReadValue(sqlite3_stmt statement, int column) =>
        raw.sqlite3_column_type(statement, column) == raw.SQLITE_NULL
            ? "NULL"
            : raw.sqlite3_column_text(statement, column).utf8_to_string();

    private void ReadRows(sqlite3_stmt statement, List<SqlRow> rows)
    {
        var count = raw.sqlite3_column_count(statement);
        while (true)
        {
            var result = raw.sqlite3_step(statement);
            if (result == raw.SQLITE_DONE)
            {
                return;
            }

            if (result != raw.SQLITE_ROW)
            {
                Check(result);
            }

            var columns = new (string, string)[count];
            for (var i = 0; i < count; i++)
            {
                columns[i] = (raw.sqlite3_column_name(statement, i).utf8_to_string(), ReadValue(statement, i));
                _charge(1 + (columns[i].Item2.Length / 64));
            }

            rows.Add(new SqlRow(columns));
        }
    }

    /// <summary>Exceptions cannot cross SQLite, so they wait until it stops.</summary>
    private int Charge()
    {
        try
        {
            _charge(StepsPerCharge);
            return 0;
        }
        catch (Exception exception)
        {
            _interruption = ExceptionDispatchInfo.Capture(exception);
            return 1;
        }
    }

    private static int Authorize(
        object userData,
        int action,
        string first,
        string second,
        string database,
        string trigger) => action switch
        {
            raw.SQLITE_ATTACH or raw.SQLITE_DETACH => raw.SQLITE_DENY,
            raw.SQLITE_PRAGMA when !_allowedPragmas.Contains(first) => raw.SQLITE_DENY,
            _ => raw.SQLITE_OK,
        };

    private void Check(int result)
    {
        if (_interruption is { } interruption)
        {
            _interruption = null;
            interruption.Throw();
        }

        if (result != raw.SQLITE_OK)
        {
            throw new SqlFailureException(raw.sqlite3_errmsg(_connection).utf8_to_string());
        }
    }
}
