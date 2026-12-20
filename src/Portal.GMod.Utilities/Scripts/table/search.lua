local pairs, next = pairs, next

function table.KeyFromValue(source, wanted)
    for key, value in pairs(source) do
        if value == wanted then return key end
    end
end

function table.HasValue(source, wanted)
    return table.KeyFromValue(source, wanted) != nil
end

function table.KeysFromValue(source, wanted)
    local keys = {}
    for key, value in pairs(source) do
        if value == wanted then keys[#keys + 1] = key end
    end

    return keys
end

function table.RemoveByValue(target, value)
    local key = table.KeyFromValue(target, value)
    if key == nil then return false end

    if isnumber(key) then
        table.remove(target, key)
    else
        target[key] = nil
    end

    return key
end

function table.GetKeys(source)
    local keys, count = {}, 0
    for key in pairs(source) do
        count = count + 1
        keys[count] = key
    end

    return keys
end

function table.MemberValuesFromKey(source, member)
    local values = {}
    for _, value in pairs(source) do
        if istable(value) && value[member] != nil then values[#values + 1] = value[member] end
    end

    return values
end

function table.GetWinningKey(source)
    local winner
    local highest = -math.huge
    for key, value in pairs(source) do
        if value > highest then winner, highest = key, value end
    end

    return winner
end

local function getLast(source)
    local lastKey, lastValue
    for key, value in pairs(source) do lastKey, lastValue = key, value end
    return lastKey, lastValue
end

function table.GetFirstKey(source)
    return (next(source))
end

function table.GetFirstValue(source)
    local _, value = next(source)
    return value
end

function table.GetLastKey(source)
    return (getLast(source))
end

function table.GetLastValue(source)
    local _, value = getLast(source)
    return value
end

-- Both functions wrap around.
function table.FindNext(source, wanted)
    local key = table.KeyFromValue(source, wanted)
    local _, value
    if key != nil then _, value = next(source, key) end
    if value == nil then return table.GetFirstValue(source) end
    return value
end

function table.FindPrev(source, wanted)
    local previous = table.GetLastValue(source)
    for _, value in pairs(source) do
        if value == wanted then return previous end
        previous = value
    end

    return previous
end

function table.Random(source)
    local position = math.random(1, table.Count(source))
    for key, value in pairs(source) do
        position = position - 1
        if position == 0 then return value, key end
    end
end
