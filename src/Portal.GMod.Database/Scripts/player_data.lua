-- Values that the database keeps for each player.

local Player = FindMetaTable("Player")
local createTable = "CREATE TABLE IF NOT EXISTS playerpdata (infoid TEXT NOT NULL PRIMARY KEY, value TEXT)"

local function getKey(ply, name)
    sql.Query(createTable)
    return SQLStr(ply:SteamID64() .. "[" .. name .. "]")
end

function Player:GetPData(name, default)
    local value = sql.QueryValue("SELECT value FROM playerpdata WHERE infoid = " .. getKey(self, name))
    if !value then return default end
    return value
end

function Player:SetPData(name, value)
    local query = "REPLACE INTO playerpdata (infoid, value) VALUES (%s, %s)"
    return sql.Query(query:format(getKey(self, name), SQLStr(value))) != false
end

function Player:RemovePData(name)
    return sql.Query("DELETE FROM playerpdata WHERE infoid = " .. getKey(self, name)) != false
end
