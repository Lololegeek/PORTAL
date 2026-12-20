function Either(condition, whenTrue, whenFalse)
    if condition then return whenTrue end
    return whenFalse
end

function Lerp(fraction, from, to)
    if fraction < 0 then return from end
    if fraction > 1 then return to end
    return from + (to - from) * fraction
end

function TimedSin(frequency, low, high, offset)
    return low + math.sin(frequency * math.tau * CurTime() + offset) * (high - low) / 2
end

function TimedCos(frequency, low, high, offset)
    return low + math.cos(frequency * math.tau * CurTime() + offset) * (high - low) / 2
end

-- Calls a function in protected mode: true and its results, or false and the error.
function ProtectedCall(func, ...)
    return pcall(func, ...)
end

function IsTableOfEntitiesValid(entities)
    if !entities then return false end

    for _, entity in pairs(entities) do
        if !IsValid(entity) then return false end
    end

    return true
end

local converters = {
    [FORCE_STRING] = tostring,
    [FORCE_NUMBER] = function(value) return tonumber(value) end,
    [FORCE_BOOL] = tobool,
    [FORCE_ANGLE] = Angle,
    [FORCE_COLOR] = function(value)
        return isvector(value) && value:ToColor() || string.ToColor(tostring(value))
    end,
    [FORCE_VECTOR] = function(value)
        return IsColor(value) && value:ToVector() || Vector(value)
    end,
}

function AccessorFunc(target, field, name, force)
    local convert = converters[force]

    target["Get" .. name] = function(self) return self[field] end
    target["Set" .. name] = function(self, value)
        if convert then value = convert(value) end
        self[field] = value
    end
end

local function compareKeys(a, b)
    if isnumber(a) && isnumber(b) then return a < b end
    return tostring(a) < tostring(b)
end

function PrintTable(source, indent, visited)
    indent, visited = indent || 0, visited || {}
    visited[source] = true

    local keys = table.GetKeys(source)
    table.sort(keys, compareKeys)
    for _, key in ipairs(keys) do
        local value = source[key]
        local label = isstring(key) && '["' .. key .. '"]' || "[" .. tostring(key) .. "]"
        Msg(string.rep("\t", indent), label)

        if istable(value) && !visited[value] then
            Msg(":\n")
            PrintTable(value, indent + 2, visited)
            visited[value] = nil
        else
            Msg("\t=\t", value, "\n")
        end
    end
end
