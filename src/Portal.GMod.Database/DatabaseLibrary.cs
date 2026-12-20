using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Database;

/// <summary>
/// Provides the <c>sql</c> library and the data of players. The database stays in memory and starts empty. Install
/// it after the entities.
/// </summary>
public sealed class DatabaseLibrary : ILuaLibrary
{
    private static readonly string[] _scripts = ["sql.lua", "player_data.lua"];
    private static readonly ScriptValue _errorField = ScriptValue.FromText("m_strError");

    private SqlDatabase? _database;

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        // Most scripts never use the database, so the first query opens it.
        _database?.Dispose();
        _database = null;
        context.Register("sql.Query", arguments =>
        {
            _database ??= new SqlDatabase(context.Charge);
            try
            {
                return [ToTable(context, _database.Run(LuaText.Decode(arguments.GetString(0))))];
            }
            catch (SqlFailureException exception)
            {
                if (context.GetGlobal("sql").TryGetTable(out var library))
                {
                    library[_errorField] = ScriptValue.FromText(exception.Message);
                }

                return [ScriptValue.FromBoolean(false)];
            }
        });
        EmbeddedScripts.Run(context, typeof(DatabaseLibrary).Assembly, _scripts);
    }

    /// <summary>Creates the list of rows, or <c>nil</c> when there is none.</summary>
    private static ScriptValue ToTable(ILuaExecutionContext context, IReadOnlyList<SqlRow> rows)
    {
        if (rows.Count == 0)
        {
            return ScriptValue.Nil;
        }

        var list = context.CreateTable();
        for (var i = 0; i < rows.Count; i++)
        {
            var row = context.CreateTable();
            foreach (var (name, value) in rows[i].Columns)
            {
                row[ScriptValue.FromText(name)] = ScriptValue.FromText(value);
            }

            context.Charge(rows[i].Columns.Count);
            list[ScriptValue.FromNumber(i + 1)] = ScriptValue.FromTable(row);
        }

        return ScriptValue.FromTable(list);
    }
}
