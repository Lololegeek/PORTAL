-- Named lists that addons fill and share.

list = {}

local lists = {}

function list.GetForEdit(name, dontCreate)
    if lists[name] == nil && !dontCreate then lists[name] = {} end
    return lists[name]
end

function list.Get(name)
    return table.Copy(list.GetForEdit(name))
end

function list.GetTable()
    return table.GetKeys(lists)
end

function list.Add(name, value)
    return table.insert(list.GetForEdit(name), value)
end

function list.Set(name, key, value)
    list.GetForEdit(name)[key] = value
end

function list.RemoveEntry(name, key)
    list.GetForEdit(name)[key] = nil
end

function list.Contains(name, value)
    for _, entry in pairs(lists[name] || {}) do
        if entry == value then return true end
    end

    return false
end

function list.HasEntry(name, key)
    return lists[name] != nil && lists[name][key] != nil
end

function list.GetEntry(name, key)
    local value = list.GetForEdit(name)[key]
    if istable(value) then return table.Copy(value) end
    return value
end
