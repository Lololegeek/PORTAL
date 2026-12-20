-- The registry of gamemodes. GAMEMODE is the one being played, and GM the one being loaded.

gamemode = {}
gmod = gmod || {}

local gamemodes = {}

function gmod.GetGamemode()
    return GAMEMODE
end

-- A gamemode loaded again updates the table in use, and then runs its OnReloaded function.
local function reload(current, class, name)
    if !current || current.FolderName != name then return end
    table.Merge(current, class)
    gamemode.Call("OnReloaded")
end

function gamemode.Register(class, name, derived)
    local current = gmod.GetGamemode()
    if current then
        reload(current, class, name)
        reload(current.BaseClass, class, name)
    end

    if name != "base" then
        local base = gamemode.Get(derived)
        if base then
            class = table.Inherit(class, base)
        else
            Msg("Warning: Couldn't find derived gamemode (", tostring(derived), ")\n")
        end
    end

    gamemodes[name] = class
    baseclass.Set("gamemode_" .. name, class)
end

function gamemode.Get(name)
    return gamemodes[name]
end

function gamemode.Call(name, ...)
    local current = gmod.GetGamemode()
    if current && current[name] == nil then return false end
    return hook.Call(name, current, ...)
end
