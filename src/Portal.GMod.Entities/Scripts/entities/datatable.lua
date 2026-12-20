-- The variables of scripted entities, declared with NetworkVar in SetupDataTables.

local entityMeta = FindMetaTable("Entity")
local slotCounts = { Int = 32, Float = 32, Bool = 32, Vector = 32, Angle = 32, Entity = 32, String = 4 }

local function read(entity, variable)
    local value = entityMeta["GetDT" .. variable.typename](entity, variable.slot)
    if variable.element then return value[variable.element] end
    return value
end

local function write(entity, variable, value)
    for _, callback in ipairs(variable.callbacks) do
        callback(entity, variable.name, read(entity, variable), value)
    end

    if variable.element then
        local whole = entityMeta["GetDT" .. variable.typename](entity, variable.slot)
        whole[variable.element] = value
        value = whole
    end

    entityMeta["SetDT" .. variable.typename](entity, variable.slot, value)
end

local function findFreeSlot(state, typename)
    for slot = 0, slotCounts[typename] - 1 do
        if !state.IsDTVarSlotUsed(nil, typename, slot) then return slot end
    end

    error("every network variable slot of type " .. typename .. " is used", 4)
end

local function addVariable(state, typename, slot, name)
    if !slotCounts[typename] then error("invalid network variable type '" .. tostring(typename) .. "'", 3) end
    if !isstring(name) then error("a network variable needs a name", 3) end

    slot = slot || findFreeSlot(state, typename)
    if slot < 0 || slot >= slotCounts[typename] then
        error("network variable slot " .. slot .. " is out of range for type " .. typename, 3)
    end

    local variable = { typename = typename, slot = slot, name = name, callbacks = {} }
    state.slots[typename] = state.slots[typename] || {}
    state.slots[typename][slot] = variable
    state.variables[name] = variable
    return variable
end

-- The slot can be omitted, which shifts the other arguments.
local function shiftArguments(slot, name, options)
    if isstring(slot) then return nil, slot, name end
    return slot, name, options
end

local function addAccessors(state, entity, variable, keyType, options)
    local name = variable.name
    entity["Set" .. name] = function(_, value) write(entity, variable, value) end
    entity["Get" .. name] = function() return read(entity, variable) end

    if options && options.KeyName then
        entity:SetupKeyValue(options.KeyName, keyType, entity["Set" .. name], entity["Get" .. name], options)
        entity:SetupEditing(name, options.KeyName, options.Edit)
    end
end

local function createMethods(state)
    local methods = {}

    function methods:DTVar(typename, slot, name)
        slot, name = shiftArguments(slot, name)
        return addVariable(state, typename, slot, name)
    end

    function methods:IsDTVarSlotUsed(typename, slot)
        return state.slots[typename] != nil && state.slots[typename][slot] != nil
    end

    function methods:NetworkVar(typename, slot, name, options)
        slot, name, options = shiftArguments(slot, name, options)
        addAccessors(state, self, addVariable(state, typename, slot, name), typename, options)
    end

    function methods:NetworkVarElement(typename, slot, element, name, options)
        if isstring(slot) then slot, element, name, options = nil, slot, element, name end

        local variable = addVariable(state, typename, slot, name)
        variable.element = element
        addAccessors(state, self, variable, "float", options)
    end

    function methods:NetworkVarNotify(name, callback)
        local variable = state.variables[name]
        if !variable then error("calling NetworkVarNotify on missing network var " .. tostring(name), 2) end
        table.insert(variable.callbacks, callback)
    end

    function methods:GetNetworkVars()
        local values = {}
        for name, variable in pairs(state.variables) do
            if variable.typename != "Entity" then values[name] = read(self, variable) end
        end

        if !table.IsEmpty(values) then return values end
    end

    function methods:RestoreNetworkVars(values)
        for name in pairs(state.variables) do
            local value = values && values[name]
            if value != nil then self["Set" .. name](self, value) end
        end
    end

    function methods:SetupKeyValue(key, keyType, set, get, options)
        state.keys[key:lower()] = table.Merge({ KeyName = key:lower(), Type = keyType, Set = set, Get = get }, options || {})
    end

    function methods:SetNetworkKeyValue(key, value)
        local entry = state.keys[key:lower()]
        local converted = entry && util.StringToType(value, entry.Type)
        if converted == nil then return end

        entry.Set(self, converted)
        return true
    end

    function methods:GetNetworkKeyValue(key)
        local entry = state.keys[key:lower()]
        if entry then return entry.Get(self) end
    end

    function methods:SetupEditing(name, key, options)
        if !options then return end
        options.title = options.title || name
        state.editing[key] = options
    end

    function methods:GetEditingData()
        return state.editing
    end

    if SERVER then
        function methods:EditValue(key, value)
            if isstring(key) && isstring(value) then self:SetNetworkKeyValue(key, value) end
        end
    end

    return methods
end

function entityMeta:InstallDataTable()
    local entity = self
    local state = { slots = {}, variables = {}, keys = {}, editing = {} }
    local methods = createMethods(state)
    state.IsDTVarSlotUsed = methods.IsDTVarSlotUsed
    for name, method in pairs(methods) do entity[name] = method end

    entity.dt = setmetatable({}, {
        __index = function(_, name)
            local variable = state.variables[name]
            if variable then return read(entity, variable) end
        end,
        __newindex = function(_, name, value)
            local variable = state.variables[name]
            if variable then write(entity, variable, value) end
        end,
    })
end
