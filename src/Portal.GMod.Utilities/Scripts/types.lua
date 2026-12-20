-- Type checks. Host objects report the name stored in their metatable.

local luaType = type
local getmetatable = getmetatable

function type(value)
    local name = luaType(value)
    if name != "userdata" then return name end

    local meta = getmetatable(value)
    return meta && meta.MetaName || "UserData"
end

local type = type

local typeIds = {
    ["nil"] = TYPE_NIL,
    ["boolean"] = TYPE_BOOL,
    ["number"] = TYPE_NUMBER,
    ["string"] = TYPE_STRING,
    ["table"] = TYPE_TABLE,
    ["function"] = TYPE_FUNCTION,
    ["thread"] = TYPE_THREAD,
}

function TypeID(value)
    local id = typeIds[luaType(value)]
    if id then return id end

    local meta = getmetatable(value)
    return meta && meta.MetaID || TYPE_USERDATA
end

function isstring(value) return luaType(value) == "string" end
function isnumber(value) return luaType(value) == "number" end
function istable(value) return luaType(value) == "table" end
function isfunction(value) return luaType(value) == "function" end
function isbool(value) return luaType(value) == "boolean" end
function isvector(value) return type(value) == "Vector" end
function isangle(value) return type(value) == "Angle" end
function ismatrix(value) return type(value) == "VMatrix" end
function ispanel(value) return type(value) == "Panel" end

-- Players, weapons and NPCs derive from the Entity metatable.
function isentity(value)
    if luaType(value) != "userdata" then return false end

    local meta = getmetatable(value)
    local base = meta && meta.MetaBaseClass
    return meta != nil && (meta.MetaName == "Entity" || (base != nil && base.MetaName == "Entity"))
end

IsEntity = isentity

local falseValues = { [false] = true, [0] = true, ["0"] = true, ["false"] = true }

function tobool(value)
    return value != nil && !falseValues[value]
end
