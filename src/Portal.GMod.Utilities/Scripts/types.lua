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

TYPE_NONE = -1
TYPE_INVALID = -1
TYPE_NIL = 0
TYPE_BOOL = 1
TYPE_LIGHTUSERDATA = 2
TYPE_NUMBER = 3
TYPE_STRING = 4
TYPE_TABLE = 5
TYPE_FUNCTION = 6
TYPE_USERDATA = 7
TYPE_THREAD = 8
TYPE_ENTITY = 9
TYPE_VECTOR = 10
TYPE_ANGLE = 11
TYPE_FILE = 34
TYPE_COLOR = 255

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
