-- Conversions between RGB and the HSV, HSL and HWB color spaces.

local floor, abs, min, max = math.floor, math.abs, math.min, math.max

-- Builds a color from its hue, the range its components span and their lowest value.
local function fromHue(hue, chroma, lowest)
    local sector = hue % 360 / 60

    local function component(peak)
        -- Distance on the color wheel to the sector where this component is strongest.
        local distance = abs((sector - peak + 3) % 6 - 3)
        local share = 0
        if distance <= 1 then
            share = 1
        elseif distance < 2 then
            share = 1 - abs(sector % 2 - 1)
        end

        return math.Clamp(floor((share * chroma + lowest) * 255), 0, 255)
    end

    return Color(component(0), component(2), component(4))
end

function HSVToColor(hue, saturation, value)
    local chroma = value * saturation
    return fromHue(hue, chroma, value - chroma)
end

function HSLToColor(hue, saturation, lightness)
    local chroma = (1 - abs(2 * lightness - 1)) * saturation
    return fromHue(hue, chroma, lightness - chroma / 2)
end

function HWBToColor(hue, whiteness, blackness)
    local value = 1 - blackness
    local saturation = value > 0 && 1 - whiteness / value || 0
    return HSVToColor(hue, saturation, value)
end

-- Returns the hue, the highest and the lowest component, both from 0 to 1.
local function analyze(color)
    local r, g, b = color.r / 255, color.g / 255, color.b / 255
    local highest, lowest = max(r, g, b), min(r, g, b)
    local range = highest - lowest
    if range == 0 then return 0, highest, lowest end

    local sector
    if highest == r then
        sector = (g - b) / range % 6
    elseif highest == g then
        sector = (b - r) / range + 2
    else
        sector = (r - g) / range + 4
    end

    return sector * 60, highest, lowest
end

function ColorToHSV(color)
    local hue, highest, lowest = analyze(color)
    return hue, highest > 0 && (highest - lowest) / highest || 0, highest
end

function ColorToHSL(color)
    local hue, highest, lowest = analyze(color)
    local lightness = (highest + lowest) / 2
    if highest == lowest then return hue, 0, lightness end
    return hue, (highest - lowest) / (1 - abs(2 * lightness - 1)), lightness
end

local meta = FindMetaTable("Color")
meta.ToHSV = ColorToHSV
meta.ToHSL = ColorToHSL

function meta:ToHWB()
    local hue, saturation, value = ColorToHSV(self)
    return hue, (1 - saturation) * value, 1 - value
end
