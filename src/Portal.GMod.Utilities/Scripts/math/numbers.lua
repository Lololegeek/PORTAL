local floor, ceil, abs = math.floor, math.ceil, math.abs
local min, max, random = math.min, math.max, math.random

math.tau = math.pi * 2
math.Max = max
math.Min = min
math.mod = math.fmod

function math.Clamp(value, low, high)
    return min(max(value, low), high)
end

function math.Rand(low, high)
    return low + random() * (high - low)
end

function math.Round(value, decimals)
    local scale = 10 ^ (decimals || 0)
    return floor(value * scale + 0.5) / scale
end

function math.Truncate(value, decimals)
    local scale = 10 ^ (decimals || 0)
    local scaled = value * scale
    return (value < 0 && ceil(scaled) || floor(scaled)) / scale
end

function math.SnapTo(value, step)
    return floor(value / step + 0.5) * step
end

function math.Sign(value)
    if value > 0 then return 1 end
    if value < 0 then return -1 end
    return 0
end

function math.Approach(current, target, step)
    step = abs(step)
    if current < target then return min(current + step, target) end
    if current > target then return max(current - step, target) end
    return target
end

function math.Remap(value, inLow, inHigh, outLow, outHigh)
    return outLow + (value - inLow) / (inHigh - inLow) * (outHigh - outLow)
end

function math.TimeFraction(start, finish, current)
    return (current - start) / (finish - start)
end

function math.IsNearlyEqual(a, b, tolerance)
    return abs(a - b) <= (tolerance || 1e-8)
end

function math.Factorial(value)
    if value < 0 then return nil end

    local result = 1
    for factor = 2, value do result = result * factor end
    return result
end

function math.DistanceSqr(x1, y1, x2, y2)
    return (x2 - x1) ^ 2 + (y2 - y1) ^ 2
end

function math.Distance(x1, y1, x2, y2)
    return math.DistanceSqr(x1, y1, x2, y2) ^ 0.5
end

math.Dist = math.Distance

function math.BinToInt(digits)
    return tonumber(digits, 2)
end

-- The result is padded to a multiple of three digits.
function math.IntToBin(value)
    local digits = ""
    repeat
        digits = value % 2 .. digits
        value = floor(value / 2)
    until value == 0 && #digits % 3 == 0

    return digits
end
