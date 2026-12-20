-- Functions that name the files of a game. Nothing is loaded without a game engine.

local function checkPath(path, name)
    if !isstring(path) then
        error("bad argument #1 to '" .. name .. "' (string expected, got " .. type(path) .. ")", 3)
    end
end

function util.PrecacheModel(path) checkPath(path, "PrecacheModel") end
function util.PrecacheSound(path) checkPath(path, "PrecacheSound") end

function Model(path)
    util.PrecacheModel(path)
    return path
end

function Sound(path)
    util.PrecacheSound(path)
    return path
end

function Particle(path)
    checkPath(path, "Particle")
    return path
end

function PrecacheParticleSystem(path) checkPath(path, "PrecacheParticleSystem") end

-- The old way to share a file with clients and run it.
function IncludeCS(path)
    if SERVER then AddCSLuaFile(path) end
    return include(path)
end
