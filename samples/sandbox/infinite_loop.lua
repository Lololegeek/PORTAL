-- Stopped by the instruction limit, even though pcall tries to swallow the error.
while true do
    pcall(function()
        while true do end
    end)
end
