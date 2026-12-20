-- Helpers around sql.Query, which returns the rows, nil without rows, or false after an error.

function sql.SQLStr(value, withoutQuotes)
    local text = tostring(value):gsub("'", "''")
    local terminator = text:find("\0", 1, true)
    if terminator then text = text:sub(1, terminator - 1) end

    if withoutQuotes then return text end
    return "'" .. text .. "'"
end

SQLStr = sql.SQLStr

local function exists(kind, name)
    local query = "SELECT name FROM sqlite_master WHERE type = %s AND name = %s"
    return istable(sql.Query(query:format(SQLStr(kind), SQLStr(name))))
end

function sql.TableExists(name) return exists("table", name) end
function sql.IndexExists(name) return exists("index", name) end

function sql.QueryRow(query, row)
    local rows = sql.Query(query)
    if !rows then return rows end
    return rows[row || 1]
end

function sql.QueryValue(query)
    local row = sql.QueryRow(query)
    if !row then return row end

    local _, value = next(row)
    return value
end

function sql.Begin() sql.Query("BEGIN") end
function sql.Commit() sql.Query("COMMIT") end

function sql.LastError()
    return sql.m_strError
end
