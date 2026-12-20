-- Each curve is defined by its "in" form. The "out" form is its mirror image, and "in-out" joins both halves.

local sqrt, cos, sin, pi = math.sqrt, math.cos, math.sin, math.pi

math.ease = {}

local function define(name, easeIn)
    math.ease["In" .. name] = easeIn

    math.ease["Out" .. name] = function(x)
        return 1 - easeIn(1 - x)
    end

    math.ease["InOut" .. name] = function(x)
        if x < 0.5 then return easeIn(2 * x) / 2 end
        return 1 - easeIn(2 - 2 * x) / 2
    end
end

define("Sine", function(x) return 1 - cos(x * pi / 2) end)
define("Quad", function(x) return x ^ 2 end)
define("Cubic", function(x) return x ^ 3 end)
define("Quart", function(x) return x ^ 4 end)
define("Quint", function(x) return x ^ 5 end)
define("Expo", function(x) return x == 0 && 0 || 2 ^ (10 * x - 10) end)
define("Circ", function(x) return 1 - sqrt(1 - x ^ 2) end)

local overshoot = 1.70158
local function back(amount)
    return function(x) return x * x * ((amount + 1) * x - amount) end
end

-- The joined forms of these two curves are not made of the plain halves.
define("Back", back(overshoot))
local wideBack = back(overshoot * 1.525)
function math.ease.InOutBack(x)
    if x < 0.5 then return wideBack(2 * x) / 2 end
    return 1 - wideBack(2 - 2 * x) / 2
end

local function elastic(period, phase)
    return function(x)
        if x == 0 || x == 1 then return x end
        return -(2 ^ (10 * x - 10)) * sin((x * 10 - phase) * 2 * pi / period)
    end
end

define("Elastic", elastic(3, 10.75))
local wideElastic = elastic(4.5, 11.125)
function math.ease.InOutElastic(x)
    if x < 0.5 then return wideElastic(2 * x) / 2 end
    return 1 - wideElastic(2 - 2 * x) / 2
end

-- Four parabolas of decreasing height, read backwards.
define("Bounce", function(x)
    x = 1 - x
    local height
    if x < 1 / 2.75 then
        height = 7.5625 * x ^ 2
    elseif x < 2 / 2.75 then
        height = 7.5625 * (x - 1.5 / 2.75) ^ 2 + 0.75
    elseif x < 2.5 / 2.75 then
        height = 7.5625 * (x - 2.25 / 2.75) ^ 2 + 0.9375
    else
        height = 7.5625 * (x - 2.625 / 2.75) ^ 2 + 0.984375
    end

    return 1 - height
end)
