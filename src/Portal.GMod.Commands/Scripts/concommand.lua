-- Console commands written in Lua. The engine calls concommand.Run when someone types one.

concommand = {}

local commands = {}
local completions = {}

function concommand.GetTable()
    return commands, completions
end

function concommand.Add(name, callback, complete, help, flags)
    if !isfunction(callback) then
        error("bad argument #2 to 'Add' (function expected, got " .. type(callback) .. ")", 2)
    end

    local key = name:lower()
    commands[key] = callback
    completions[key] = complete
    AddConsoleCommand(name, help, flags)
end

function concommand.Remove(name)
    commands[name:lower()] = nil
    completions[name:lower()] = nil
end

function concommand.Run(ply, name, arguments, argumentText)
    local callback = commands[name:lower()]
    if !callback then
        MsgN("Unknown command: ", name)
        return false
    end

    callback(ply, name, arguments, argumentText)
    return true
end

function concommand.AutoComplete(name, argumentText, arguments)
    local complete = completions[name:lower()]
    if complete then return complete(name, argumentText, arguments) end
end
