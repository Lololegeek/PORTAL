-- The classes others derive from. A server directory replaces them with the files of its own base gamemode.

local function ignore() end

scripted_ents.Register({
    Type = "anim",
    Base = "base_entity",
    PrintName = "Base Entity",
    Spawnable = false,
    Initialize = ignore,
    Think = ignore,
    OnRestore = ignore,
    KeyValue = ignore,
    AcceptInput = function() return false end,
    UpdateTransmitState = function() return TRANSMIT_PVS end,
}, "base_entity")

for _, entityType in ipairs({ "anim", "point", "brush", "filter", "ai" }) do
    scripted_ents.Register({ Type = entityType, Base = "base_entity" }, "base_" .. entityType)
end

local function createAmmo()
    return { ClipSize = -1, DefaultClip = -1, Automatic = false, Ammo = "none" }
end

weapons.Register({
    Base = "weapon_base",
    PrintName = "Base Weapon",
    Spawnable = false,
    Primary = createAmmo(),
    Secondary = createAmmo(),
    Initialize = ignore,
    Think = ignore,
    Deploy = function() return true end,
    Holster = function() return true end,
}, "weapon_base")
