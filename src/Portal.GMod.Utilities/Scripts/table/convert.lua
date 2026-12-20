local pairs = pairs

function table.Flip(source)
    local flipped = {}
    for key, value in pairs(source) do flipped[value] = key end
    return flipped
end

function table.ClearKeys(source, saveKey)
    local list = {}
    for key, value in pairs(source) do
        if saveKey then value.__key = key end
        list[#list + 1] = value
    end

    return list
end

function table.LowerKeyNames(source)
    local result = {}
    for key, value in pairs(source) do
        if istable(value) then value = table.LowerKeyNames(value) end
        if isstring(key) then key = string.lower(key) end
        result[key] = value
    end

    return result
end

-- Turns { { Key = "a", Value = 1 } } into { a = 1 }.
function table.CollapseKeyValue(source)
    local result = {}
    for _, entry in pairs(source) do
        local value = entry.Value
        result[entry.Key] = istable(value) && table.CollapseKeyValue(value) || value
    end

    return result
end

-- Replaces typed values with tables of plain text, omitting components that have their default value.
local function omit(value, default)
    if value != default then return value end
end

local writers = {
    Vector = function(v) return { __type = "Vector", x = v.x, y = omit(v.y, 0), z = omit(v.z, 0) } end,
    Angle = function(a) return { __type = "Angle", p = omit(a.p, 0), y = omit(a.y, 0), r = omit(a.r, 0) } end,
    Color = function(c)
        return { __type = "Color", r = omit(c.r, 255), g = omit(c.g, 255), b = omit(c.b, 255), a = omit(c.a, 255) }
    end,
    boolean = function(b) return { __type = "Bool", tostring(b) } end,
}

local readers = {
    Vector = function(t) return Vector(t.x, t.y, t.z) end,
    Angle = function(t) return Angle(t.p, t.y, t.r) end,
    Color = function(t) return Color(t.r || 255, t.g || 255, t.b || 255, t.a || 255) end,
    Bool = function(t) return t[1] == "true" end,
}

function table.Sanitise(source, visited)
    visited = visited || {}
    local result = {}
    for key, value in pairs(source) do
        local write = writers[IsColor(value) && "Color" || type(value)]
        if write then
            result[key] = write(value)
        elseif istable(value) && !visited[value] then
            visited[value] = true
            result[key] = table.Sanitise(value, visited)
        else
            result[key] = tostring(value)
        end
    end

    return result
end

function table.DeSanitise(source, visited)
    visited = visited || {}
    local result = {}
    for key, value in pairs(source) do
        if istable(value) && !IsColor(value) && !visited[value] then
            visited[value] = true
            if value.__type then
                local read = readers[value.__type]
                value = read && read(value)
            else
                value = table.DeSanitise(value, visited)
            end
        end

        result[key] = value
    end

    return result
end

local function describeKey(key)
    if isnumber(key) || isbool(key) then return "[" .. tostring(key) .. "]" end
    return tostring(key)
end

local function describeValue(value)
    if isstring(value) then return '"' .. value .. '"' end
    if isvector(value) || isangle(value) then
        return type(value) .. "(" .. table.concat(value:ToTable(), ",") .. ")"
    end

    return tostring(value)
end

local function describeEntries(source, nice, depth, visited)
    local lines = {}
    local indent = nice && string.rep("\t", depth + 2) || ""
    local tab, lineBreak = nice && "\t" || "", nice && "\n" || ""
    local isList = table.IsSequential(source)

    for key, value in pairs(source) do
        local prefix = indent .. (isList && "" || describeKey(key) .. tab .. "=") .. tab
        if istable(value) && !visited[value] then
            visited[value] = true
            if IsColor(value) then
                value = "Color(" .. table.concat(value:ToTable(), ",") .. ")"
            else
                local closing = nice && string.rep("\t", depth + 4) || ""
                value = "{" .. lineBreak .. describeEntries(value, nice, depth + 1, visited) .. closing .. "}"
            end
        else
            value = describeValue(value)
        end

        lines[#lines + 1] = prefix .. value .. "," .. lineBreak
    end

    return table.concat(lines)
end

function table.ToString(source, name, nice)
    local tab, lineBreak = nice && "\t" || "", nice && "\n" || ""
    local prefix = name && name .. tab .. "=" .. tab || ""
    return prefix .. "{" .. lineBreak .. describeEntries(source, nice, 0, {}) .. "}"
end
