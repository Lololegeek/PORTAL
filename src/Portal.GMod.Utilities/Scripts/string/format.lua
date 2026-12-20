Format = string.format
string.gfind = string.gmatch

-- Strings can be indexed by position: ("abc")[2] is "b".
local sub = string.sub
getmetatable("").__index = function(text, key)
    local member = string[key]
    if member != nil then return member end

    local position = tonumber(key)
    if position then return sub(text, position, position) end
end
