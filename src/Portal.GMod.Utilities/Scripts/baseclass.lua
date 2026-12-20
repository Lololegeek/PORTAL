-- Tables shared between classes, so that a class can call the functions of its base.
-- DEFINE_BASECLASS("name") is translated to: local BaseClass = baseclass.Get("name")

baseclass = {}

local classes = {}

-- The table exists before the class does, as classes load in any order.
function baseclass.Get(name)
    if ENT then ENT.Base = name end
    if SWEP then SWEP.Base = name end

    classes[name] = classes[name] || {}
    return classes[name]
end

function baseclass.Set(name, class)
    if classes[name] then
        table.Merge(classes[name], class)
        setmetatable(classes[name], getmetatable(class))
    else
        classes[name] = class
    end

    classes[name].ThisClass = name
end
