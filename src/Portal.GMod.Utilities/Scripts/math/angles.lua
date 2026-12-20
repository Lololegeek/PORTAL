function math.NormalizeAngle(degrees)
    return (degrees + 180) % 360 - 180
end

function math.AngleDifference(a, b)
    return math.NormalizeAngle(a - b)
end

function math.ApproachAngle(current, target, step)
    return math.Approach(current, current + math.AngleDifference(target, current), step)
end
