-- The module system of Lua 5.1. The translator makes the rest of a file use the table that module() returns.

local getmetatable, setmetatable = getmetatable, setmetatable
local globals = _G

package = { loaded = {} }

local loaded = package.loaded

function package.seeall(target)
    local meta = getmetatable(target)
    if !meta then
        meta = {}
        setmetatable(target, meta)
    end

    meta.__index = globals
end

-- A name such as "math.ease" is a table inside another.
local function findOrCreate(path)
    local current = globals
    for name in path:gmatch("[^%.]+") do
        local child = rawget(current, name)
        if child == nil then
            child = {}
            rawset(current, name, child)
        elseif !istable(child) then
            error("name conflict for module '" .. path .. "'", 3)
        end

        current = child
    end

    return current
end

function module(name, ...)
    local target = loaded[name]
    if !istable(target) then
        target = findOrCreate(name)
        loaded[name] = target
    end

    if rawget(target, "_NAME") == nil then
        target._M = target
        target._NAME = name
        target._PACKAGE = name:match("^(.*%.)[^%.]*$") || ""
    end

    for _, option in ipairs({ ... }) do option(target) end
    return target
end
