-- The settings of the physics environment. They are kept for scripts that read them back; applying them needs a
-- game engine. The values are those the wiki documents.
physenv = {}

local settings = {
    LookAheadTimeObjectsVsObject = 0.5,
    LookAheadTimeObjectsVsWorld = 1,
    MaxCollisionChecksPerTimestep = 50000,
    MaxCollisionsPerObjectPerTimestep = 10,
    MaxVelocity = 4000,
    MaxAngularVelocity = 7272.7280273438,
    MinFrictionMass = 10,
    MaxFrictionMass = 2500,
}
local gravity = Vector(0, 0, -600)
local airDensity = 2

function physenv.GetPerformanceSettings()
    local copy = {}
    for key, value in pairs(settings) do copy[key] = value end
    return copy
end

-- Missing keys keep their value.
function physenv.SetPerformanceSettings(values)
    if !istable(values) then error("bad argument #1 to 'SetPerformanceSettings' (table expected)", 2) end
    for key in pairs(settings) do
        if isnumber(values[key]) then settings[key] = values[key] end
    end
end

function physenv.GetGravity() return Vector(gravity) end

function physenv.SetGravity(value)
    if !isvector(value) then error("bad argument #1 to 'SetGravity' (Vector expected)", 2) end
    gravity = Vector(value)
end

function physenv.GetAirDensity() return airDensity end

function physenv.SetAirDensity(value)
    if !isnumber(value) then error("bad argument #1 to 'SetAirDensity' (number expected)", 2) end
    airDensity = value
end
