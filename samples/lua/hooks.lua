-- Hooks run in the order they were added. The first non-nil result stops the event.
hook.Add("PlayerSay", "log", function(name, text)
    print(name .. ": " .. text)
end)

hook.Add("PlayerSay", "commands", function(name, text)
    if text == "!help" then
        return "help was requested by " .. name
    end
end)

print(hook.Run("PlayerSay", "Alice", "hello"))
print(hook.Run("PlayerSay", "Bob", "!help"))

hook.Remove("PlayerSay", "log")
print(hook.Run("PlayerSay", "Carol", "!help"))
