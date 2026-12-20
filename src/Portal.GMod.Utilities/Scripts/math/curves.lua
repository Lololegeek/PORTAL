-- Curves work on numbers and on anything with + and *, such as vectors.

function math.QuadraticBezier(t, start, control, finish)
    local s = 1 - t
    return start * (s * s) + control * (2 * s * t) + finish * (t * t)
end

function math.CubicBezier(t, start, control1, control2, finish)
    local s = 1 - t
    return start * (s * s * s) + control1 * (3 * s * s * t) + control2 * (3 * s * t * t) + finish * (t * t * t)
end

-- Cubic Hermite spline.
function math.CHSpline(t, start, startTangent, finish, finishTangent)
    if t <= 0 then return start end
    if t >= 1 then return finish end

    local s = 1 - t
    return start * ((1 + 2 * t) * s * s)
        + startTangent * (t * s * s)
        + finish * (t * t * (3 - 2 * t))
        + finishTangent * (t * t * -s)
end

-- Cox-de Boor recursion for evenly spaced knots, where knot i is at (i - 3) * spacing.
function math.calcBSplineN(i, order, t, spacing)
    local knot = (i - 3) * spacing
    if order <= 1 then
        return t >= knot && t < knot + spacing && 1 || 0
    end

    local width = (order - 1) * spacing
    if width <= 0 then return 0 end

    local rising = (t - knot) * math.calcBSplineN(i, order - 1, t, spacing)
    local falling = (knot + order * spacing - t) * math.calcBSplineN(i + 1, order - 1, t, spacing)
    return (rising + falling) / width
end

function math.BSplinePoint(t, points, duration)
    local spacing = duration / (#points - 3)
    local result = Vector()
    for i, point in ipairs(points) do
        result:Add(point * math.calcBSplineN(i, 4, t + spacing, spacing))
    end

    return result
end

function math.EaseInOut(progress, easeIn, easeOut)
    if progress == 0 || progress == 1 then return progress end

    easeIn, easeOut = easeIn || 0, easeOut || 1
    local total = easeIn + easeOut
    if total == 0 then return progress end
    if total > 1 then
        easeIn, easeOut = easeIn / total, easeOut / total
    end

    -- Constant acceleration, then constant speed, then constant deceleration.
    local speed = 2 / (2 - easeIn - easeOut)
    if progress < easeIn then
        return speed * progress * progress / (2 * easeIn)
    elseif progress < 1 - easeOut then
        return speed * (progress - easeIn / 2)
    end

    local remaining = 1 - progress
    return 1 - speed * remaining * remaining / (2 * easeOut)
end
