-- Vector and Angle helpers that depend on math.random, so that math.randomseed applies to them.

local Rand = math.Rand
local vectorMeta, angleMeta = FindMetaTable("Vector"), FindMetaTable("Angle")

function vectorMeta:Random(low, high)
    low, high = low || -1, high || 1
    self:SetUnpacked(Rand(low, high), Rand(low, high), Rand(low, high))
end

function angleMeta:Random(low, high)
    low, high = low || -360, high || 360
    self:SetUnpacked(Rand(low, high), Rand(low, high), Rand(low, high))
end

function VectorRand(low, high)
    local vector = Vector()
    vector:Random(low, high)
    return vector
end

function AngleRand(low, high)
    return Angle(
        Rand(low || -90, high || 90),
        Rand(low || -180, high || 180),
        Rand(low || -180, high || 180))
end

function angleMeta:SnapTo(component, degrees)
    if degrees == 0 then
        ErrorNoHalt("Angle:SnapTo needs a step other than zero")
    elseif !isnumber(self[component]) then
        ErrorNoHalt("Angle:SnapTo does not know the component '" .. tostring(component) .. "'")
    else
        self[component] = math.NormalizeAngle(math.SnapTo(self[component], degrees))
    end

    return self
end

vector_origin = Vector(0, 0, 0)
vector_up = Vector(0, 0, 1)
angle_zero = Angle(0, 0, 0)
