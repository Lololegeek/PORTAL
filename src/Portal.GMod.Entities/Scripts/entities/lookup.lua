-- Searches through the connected players.

function player.Iterator()
    return ipairs(player.GetAll())
end

-- Unlike most functions about entities, these return false when nobody matches.
local function findBy(method, expected)
    for _, ply in player.Iterator() do
        if ply[method](ply) == expected then return ply end
    end

    return false
end

function player.GetBySteamID(steamID)
    return findBy("SteamID", string.upper(steamID))
end

function player.GetBySteamID64(steamID64)
    return findBy("SteamID64", steamID64)
end

function player.GetByAccountID(accountID)
    return findBy("AccountID", accountID)
end

function player.GetByUniqueID(uniqueID)
    return findBy("UniqueID", uniqueID)
end
