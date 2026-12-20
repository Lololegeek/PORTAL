local sort = table.sort

-- Iterates over a list of keys. Values are read as the loop goes.
local function iterate(source, keys)
    local index = 0
    return function()
        index = index + 1
        local key = keys[index]
        if key != nil then return key, source[key] end
    end
end

function SortedPairs(source, descending)
    local keys = table.GetKeys(source)
    sort(keys, function(a, b)
        if descending then return a > b end
        return a < b
    end)

    return iterate(source, keys)
end

-- Iterates over a snapshot of { key, value, rank } entries.
local function iterateEntries(source, rank, compare)
    local entries = {}
    for key, value in pairs(source) do
        entries[#entries + 1] = { key = key, value = value, rank = rank(value) }
    end

    compare(entries)

    local index = 0
    return function()
        index = index + 1
        local entry = entries[index]
        if entry then return entry.key, entry.value end
    end
end

function SortedPairsByValue(source, descending)
    return iterateEntries(source, function(value) return value end, function(entries)
        sort(entries, function(a, b)
            if descending then return a.rank > b.rank end
            return a.rank < b.rank
        end)
    end)
end

function SortedPairsByMemberValue(source, member, descending)
    return iterateEntries(source, function(value) return value[member] end, function(entries)
        table.SortByMember(entries, "rank", !descending)
    end)
end

function RandomPairs(source)
    return iterateEntries(source, function() end, table.Shuffle)
end
