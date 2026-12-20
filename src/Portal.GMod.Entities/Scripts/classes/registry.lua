-- The registries of scripted entities and weapons. Both inherit in the same way.

local function inherit(target, base)
    for key, value in pairs(base) do
        local own = target[key]
        if own == nil then
            target[key] = value
        elseif key != "BaseClass" && istable(own) && istable(value) then
            inherit(own, value)
        end
    end

    return target
end

local function copyMembers(class, result)
    for key, value in pairs(class) do
        if istable(value) then value = table.Copy(value) end
        result[key] = value
    end
end

-- The settings tell what differs between the two registries:
--   event                    the hook that can refuse a class
--   kind                     the word used in messages
--   create(class, name)      builds what GetStored returns
--   getClass(stored)         gets the table of the class back
--   getBase(stored)          gets the name of the base class
local function createRegistry(settings)
    local library = {}
    local registry = {}
    local aliases = {}

    local function build(name, result, visited)
        local stored = registry[name]
        visited[name] = true
        copyMembers(settings.getClass(stored), result)

        local base = settings.getBase(stored)
        if base == name then return result end

        result.Base = result.Base || base
        if registry[base] == nil then
            Msg("ERROR: Trying to derive ", settings.kind, " ", name, " from non existent ", tostring(base), "!\n")
        elseif visited[base] then
            Msg("ERROR: The ", settings.kind, " ", name, " derives from itself!\n")
        else
            local parent = build(base, {}, visited)
            inherit(result, parent)
            result.BaseClass = parent
        end

        return result
    end

    -- Existing entities receive the new functions of their class when a file is loaded again.
    local function refresh(name)
        for _, entity in ents.Iterator() do
            local class = entity:GetClass()
            if class == name || library.IsBasedOn(class, name) then
                table.Merge(entity:GetTable(), library.Get(class))
                if entity.OnReloaded then entity:OnReloaded() end
            end
        end
    end

    function library.Register(class, name)
        if hook.Run(settings.event, class, name) == false then return end
        if isstring(class.ClassNameOverride) then name = class.ClassNameOverride end

        local isReload = registry[name] != nil
        class.ClassName = name
        registry[name] = settings.create(class, name)
        if isReload then refresh(name) end
    end

    function library.Get(name, result)
        name = aliases[name] || name
        if registry[name] == nil then return nil end
        return build(name, result || {}, {})
    end

    function library.GetStored(name)
        return registry[name]
    end

    function library.IsBasedOn(name, base)
        local visited = {}
        while registry[name] != nil && !visited[name] do
            visited[name] = true
            local parent = settings.getBase(registry[name])
            if parent == name then return false end
            if parent == base then return true end
            name = parent
        end

        return false
    end

    -- Classes load in any order, so their bases are only known once all of them are there.
    function library.OnLoaded()
        for name in pairs(registry) do baseclass.Set(name, library.Get(name)) end
    end

    return library, registry, aliases
end

local entityBases = { anim = "base_anim", point = "base_point", brush = "base_brush", filter = "base_filter" }
local storedEntities, entityAliases

scripted_ents, storedEntities, entityAliases = createRegistry({
    event = "PreRegisterSENT",
    kind = "entity",
    create = function(class, name)
        local base = class.Base || entityBases[class.Type]
        if !base then Msg("WARNING: Scripted entity ", name, " has an invalid base entity!\n") end

        if class.Spawnable then
            list.Set("SpawnableEntities", name, {
                ClassName = name,
                PrintName = class.PrintName,
                Category = class.Category,
                SubCategory = class.SubCategory,
                Author = class.Author,
                Information = class.Information,
                AdminOnly = class.AdminOnly,
                NormalOffset = class.NormalOffset,
                DropToFloor = class.DropToFloor,
                ScriptedEntityType = class.ScriptedEntityType,
                IconOverride = class.IconOverride,
            })
        end

        return { type = class.Type, t = class, isBaseType = true, Base = base }
    end,
    getClass = function(stored) return stored.t end,
    getBase = function(stored) return stored.Base end,
})

function scripted_ents.GetList()
    return table.Copy(storedEntities)
end

function scripted_ents.GetSpawnable()
    local spawnable = {}
    for _, stored in pairs(storedEntities) do
        if stored.t.Spawnable then table.insert(spawnable, stored.t) end
    end

    return spawnable
end

function scripted_ents.GetType(name)
    for entityType, base in pairs(entityBases) do
        if name == base then return entityType end
    end

    local class = scripted_ents.Get(name)
    return class && class.Type || nil
end

function scripted_ents.GetMember(name, member)
    local visited = {}
    while storedEntities[name] != nil && !visited[name] do
        visited[name] = true
        local value = storedEntities[name].t[member]
        if value != nil then return value end
        name = storedEntities[name].Base
    end
end

function scripted_ents.Alias(alias, name)
    entityAliases[alias] = name
end

local storedWeapons

weapons, storedWeapons = createRegistry({
    event = "PreRegisterSWEP",
    kind = "weapon",
    create = function(class, name)
        list.Set("Weapon", name, {
            ClassName = name,
            PrintName = class.PrintName || name,
            Category = class.Category || "#spawnmenu.category.other",
            SubCategory = class.SubCategory,
            Spawnable = class.Spawnable,
            AdminOnly = class.AdminOnly,
            ScriptedEntityType = class.ScriptedEntityType,
            IconOverride = class.IconOverride,
        })
        return class
    end,
    getClass = function(stored) return stored end,
    getBase = function(stored) return stored.Base || "weapon_base" end,
})

function weapons.GetList()
    local classes = {}
    for _, class in pairs(storedWeapons) do table.insert(classes, class) end
    return classes
end
