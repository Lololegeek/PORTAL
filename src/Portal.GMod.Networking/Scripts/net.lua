-- The part of the net library that Garry's Mod also writes in Lua, so that addons can extend it.

net.Receivers = {}

MAX_EDICT_BITS = 13
MAX_PLAYER_BITS = math.ceil(math.log(game.MaxPlayers() + 1) / math.log(2))

local headerBits = 16
local typeBits = 8
local lengthBits = 32
local channelBits = 8

function net.Receive(name, callback)
    net.Receivers[name:lower()] = callback
end

-- The engine calls this function for each message. The length that receivers get leaves out the message name.
function net.Incoming(length, sender)
    local name = util.NetworkIDToString(net.ReadHeader())
    local callback = name && net.Receivers[name:lower()]
    if callback then callback(length - headerBits, sender) end
end

net.WriteBool = net.WriteBit

function net.ReadBool()
    return net.ReadBit() == 1
end

function net.WriteEntity(entity)
    net.WriteUInt(IsValid(entity) && entity:EntIndex() || 0, MAX_EDICT_BITS)
end

function net.ReadEntity()
    return Entity(net.ReadUInt(MAX_EDICT_BITS))
end

function net.WritePlayer(ply)
    local isPlayer = IsValid(ply) && ply:IsPlayer()
    net.WriteUInt(isPlayer && ply:EntIndex() || 0, MAX_PLAYER_BITS)
end

function net.ReadPlayer()
    return Entity(net.ReadUInt(MAX_PLAYER_BITS))
end

function net.WriteColor(color, hasAlpha)
    if !IsColor(color) then
        error("bad argument #1 to 'WriteColor' (Color expected, got " .. type(color) .. ")", 2)
    end

    for _, channel in ipairs({ "r", "g", "b" }) do net.WriteUInt(color[channel], channelBits) end
    if hasAlpha != false then net.WriteUInt(color.a, channelBits) end
end

function net.ReadColor(hasAlpha)
    local red = net.ReadUInt(channelBits)
    local green = net.ReadUInt(channelBits)
    local blue = net.ReadUInt(channelBits)
    return Color(red, green, blue, hasAlpha != false && net.ReadUInt(channelBits) || 255)
end

-- Only a table inside itself is a problem. The same table can appear twice.
local function containsItself(value, parents)
    if !istable(value) then return false end
    if parents[value] then return true end

    parents[value] = true
    for key, item in pairs(value) do
        if containsItself(key, parents) || containsItself(item, parents) then return true end
    end

    parents[value] = nil
    return false
end

function net.WriteTable(source, isSequential)
    if containsItself(source, {}) then error("net.WriteTable: a table cannot contain itself", 2) end

    if isSequential then
        net.WriteUInt(#source, lengthBits)
        for _, value in ipairs(source) do net.WriteType(value) end
        return
    end

    for key, value in pairs(source) do
        net.WriteType(key)
        net.WriteType(value)
    end

    net.WriteType(nil)
end

function net.ReadTable(isSequential)
    local result = {}
    if isSequential then
        for index = 1, net.ReadUInt(lengthBits) do
            -- A damaged message can announce more values than it has.
            if net.BytesLeft() == 0 then break end
            result[index] = net.ReadType()
        end

        return result
    end

    local key = net.ReadType()
    while key != nil do
        result[key] = net.ReadType()
        key = net.ReadType()
    end

    return result
end

-- Addons add their own types to these tables.
net.WriteVars = {}
net.ReadVars = {}

local function addType(id, write, read)
    net.WriteVars[id] = function(typeId, value)
        net.WriteUInt(typeId, typeBits)
        write(value)
    end
    net.ReadVars[id] = function() return read() end
end

addType(TYPE_NIL, function() end, function() return nil end)
addType(TYPE_BOOL, net.WriteBool, net.ReadBool)
addType(TYPE_NUMBER, net.WriteDouble, net.ReadDouble)
addType(TYPE_STRING, net.WriteString, net.ReadString)
addType(TYPE_TABLE, net.WriteTable, net.ReadTable)
addType(TYPE_ENTITY, net.WriteEntity, net.ReadEntity)
addType(TYPE_VECTOR, net.WriteVector, net.ReadVector)
addType(TYPE_ANGLE, net.WriteAngle, net.ReadAngle)
addType(TYPE_COLOR, net.WriteColor, net.ReadColor)

function net.WriteType(value)
    local typeId = IsColor(value) && TYPE_COLOR || TypeID(value)
    local write = net.WriteVars[typeId]
    if !write then error("net.WriteType: cannot write a " .. type(value) .. " (type " .. typeId .. ")", 2) end

    write(typeId, value)
end

function net.ReadType(typeId)
    typeId = typeId || net.ReadUInt(typeBits)
    local read = net.ReadVars[typeId]
    if !read then error("net.ReadType: cannot read type " .. typeId, 2) end

    return read()
end
