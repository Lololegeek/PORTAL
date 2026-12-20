-- Entity methods and functions built on those of the host.

local entityMeta = FindMetaTable("Entity")

function entityMeta:GetColor()
    return Color(self:GetColor4Part())
end

function entityMeta:SetColor(color)
    if color then
        self:SetColor4Part(color.r, color.g, color.b, color.a || 255)
    else
        self:SetColor4Part(255, 255, 255, 255)
    end
end

function entityMeta:GetVar(name, default)
    local value = self:GetTable()[name]
    if value == nil then return default end
    return value
end

function entityMeta:SetVar(name, value)
    self:GetTable()[name] = value
end

function ents.FindByClassAndParent(class, parent)
    if !IsValid(parent) then return end

    local found = {}
    for _, entity in ipairs(ents.FindByClass(class)) do
        if entity:GetParent() == parent then found[#found + 1] = entity end
    end

    if #found > 0 then return found end
end

function ents.Iterator()
    return ipairs(ents.GetAll())
end

function SafeRemoveEntity(entity)
    if IsValid(entity) && !entity:IsPlayer() then entity:Remove() end
end

function SafeRemoveEntityDelayed(entity, delay)
    timer.Simple(delay, function() SafeRemoveEntity(entity) end)
end

if SERVER then
    function entityMeta:SetCreator(creator)
        if creator != nil && !isentity(creator) then
            error("bad argument #1 to 'SetCreator' (Entity expected, got " .. type(creator) .. ")", 2)
        end

        self.m_PlayerCreator = creator || NULL
    end

    function entityMeta:GetCreator()
        return self.m_PlayerCreator || NULL
    end

    function entityMeta:GetSpawnFlags()
        return tonumber(self:GetKeyValues().spawnflags) || 0
    end

    function entityMeta:HasSpawnFlags(flags)
        return bit.band(self:GetSpawnFlags(), flags) == flags
    end

    function entityMeta:SetSpawnFlags(flags)
        self:SetKeyValue("spawnflags", flags)
    end

    function entityMeta:AddSpawnFlags(flags)
        self:SetSpawnFlags(bit.bor(self:GetSpawnFlags(), flags))
    end

    function entityMeta:RemoveSpawnFlags(flags)
        self:SetSpawnFlags(bit.band(self:GetSpawnFlags(), bit.bnot(flags)))
    end
end
