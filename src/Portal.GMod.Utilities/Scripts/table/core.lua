local pairs, next, insert = pairs, next, table.insert

function table.Pack(...)
    return { ... }, select("#", ...)
end

function table.Count(source)
    local count = 0
    for _ in pairs(source) do count = count + 1 end
    return count
end

function table.IsEmpty(source)
    return next(source) == nil
end

function table.IsSequential(source)
    local index = 0
    for _ in pairs(source) do
        index = index + 1
        if source[index] == nil then return false end
    end

    return true
end

function table.Empty(target)
    for key in pairs(target) do target[key] = nil end
end

-- "copies" maps the tables already copied, which keeps shared and circular references.
function table.Copy(source, copies)
    if source == nil then return nil end

    copies = copies || {}
    local copy = setmetatable({}, getmetatable(source))
    copies[source] = copy
    for key, value in pairs(source) do
        if istable(value) then value = copies[value] || table.Copy(value, copies) end
        copy[key] = value
    end

    return copy
end

function table.Merge(target, source, forceOverride)
    for key, value in pairs(source) do
        if !forceOverride && istable(value) && istable(target[key]) then
            table.Merge(target[key], value)
        else
            target[key] = value
        end
    end

    return target
end

function table.CopyFromTo(source, target)
    table.Empty(target)
    table.Merge(target, source)
end

function table.Inherit(target, base)
    for key, value in pairs(base) do
        if target[key] == nil then target[key] = value end
    end

    target.BaseClass = base
    return target
end

function table.Add(target, source)
    if target == source || !istable(source) then return target end

    target = istable(target) && target || {}
    for _, value in pairs(source) do insert(target, value) end
    return target
end

function table.ForceInsert(target, value)
    target = target || {}
    insert(target, value)
    return target
end

function table.move(source, first, last, position, target)
    target = target || source

    -- Copying backwards keeps the values that an overlapping move would overwrite.
    if position > first then
        for i = last - first, 0, -1 do target[position + i] = source[first + i] end
    else
        for i = 0, last - first do target[position + i] = source[first + i] end
    end

    return target
end

function table.maxn(source)
    local highest = 0
    for key in pairs(source) do
        if isnumber(key) && key > highest then highest = key end
    end

    return highest
end

function table.getn(source) return #source end

function table.ForEach(source, callback)
    for key, value in pairs(source) do callback(key, value) end
end

-- The Lua 5.0 functions stop at the first result.
function table.foreach(source, callback)
    for key, value in pairs(source) do
        local result = callback(key, value)
        if result != nil then return result end
    end
end

function table.foreachi(source, callback)
    for index = 1, #source do
        local result = callback(index, source[index])
        if result != nil then return result end
    end
end

-- Unlike the Lua function, it returns the index of the new value.
function table.insert(target, ...)
    insert(target, ...)
    if select("#", ...) == 1 then return #target end
    return (...)
end
