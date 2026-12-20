local sort = table.sort

function table.SortDesc(target)
    sort(target, function(a, b) return a > b end)
end

-- Returns the keys sorted by value. As in Garry's Mod, the default order is descending and "ascending" reverses it.
function table.SortByKey(source, ascending)
    local keys = table.GetKeys(source)
    sort(keys, function(a, b)
        if ascending then return source[a] < source[b] end
        return source[a] > source[b]
    end)

    return keys
end

-- Entries without the member come first in descending order and last in ascending order.
function table.SortByMember(target, member, ascending)
    local function read(entry)
        local value = istable(entry) && entry[member] || nil
        return isstring(value) && string.lower(value) || value
    end

    sort(target, function(a, b)
        a, b = read(a), read(b)
        if ascending then a, b = b, a end
        if a == nil || b == nil then return a == nil && b != nil end
        return a > b
    end)
end

function table.Shuffle(target)
    for i = #target, 2, -1 do
        local j = math.random(1, i)
        target[i], target[j] = target[j], target[i]
    end
end

function table.Reverse(source)
    local reversed = {}
    for i = #source, 1, -1 do reversed[#reversed + 1] = source[i] end
    return reversed
end
