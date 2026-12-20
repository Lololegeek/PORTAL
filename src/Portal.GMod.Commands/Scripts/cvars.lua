-- Functions about console variables that are written in Lua in Garry's Mod too.

cvars = {}

local callbacks = {}

function cvars.GetConVarCallbacks(name, create)
    if create && !callbacks[name] then callbacks[name] = {} end
    return callbacks[name]
end

-- A callback is a function, or a table with the function and its identifier.
local function findCallback(list, identifier)
    for index, callback in ipairs(list) do
        if istable(callback) && callback[2] == identifier then return index end
    end
end

function cvars.AddChangeCallback(name, callback, identifier)
    local list = cvars.GetConVarCallbacks(name, true)
    if !identifier then
        table.insert(list, callback)
        return
    end

    list[findCallback(list, identifier) || #list + 1] = { callback, identifier }
end

function cvars.RemoveChangeCallback(name, identifier)
    local list = cvars.GetConVarCallbacks(name, true)
    local index = findCallback(list, identifier)
    if index then table.remove(list, index) end
end

-- The engine calls this function when a variable changes.
function cvars.OnConVarChanged(name, old, new)
    for _, callback in ipairs(table.Copy(callbacks[name] || {})) do
        local run = istable(callback) && callback[1] || callback
        run(name, old, new)
    end
end

local function addReader(name, method)
    cvars[name] = function(variableName, default)
        local variable = GetConVar(variableName)
        if !variable then return default end
        return variable[method](variable)
    end
end

addReader("String", "GetString")
addReader("Number", "GetFloat")
addReader("Bool", "GetBool")
