TYPE_COLOR = 255

local meta = {}
meta.__index = meta
RegisterMetaTable("Color", meta)
meta.MetaID = TYPE_COLOR

local function toComponent(value)
    return math.min(tonumber(value), 255)
end

function Color(r, g, b, a)
    return setmetatable({
        r = toComponent(r),
        g = toComponent(g),
        b = toComponent(b),
        a = toComponent(a || 255),
    }, meta)
end

function IsColor(value)
    return istable(value) && getmetatable(value) == meta
end

function ColorAlpha(color, alpha)
    return Color(color.r, color.g, color.b, alpha)
end

function ColorRand(randomAlpha)
    local random = math.random
    return Color(random(0, 255), random(0, 255), random(0, 255), randomAlpha && random(0, 255) || 255)
end

-- Lua-CSharp also calls __eq when the other value is not a table.
function meta.__eq(a, b)
    if !istable(a) || !istable(b) then return false end
    return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a
end

function meta:__tostring()
    return string.format("%d %d %d %d", self:Unpack())
end

function meta:Unpack()
    return self.r, self.g, self.b, self.a
end

function meta:SetUnpacked(r, g, b, a)
    self.r, self.g, self.b, self.a = r || 255, g || 255, b || 255, a || 255
end

function meta:ToTable()
    return { self:Unpack() }
end

function meta:Copy()
    return Color(self:Unpack())
end

function meta:Lerp(target, fraction)
    return Color(
        Lerp(fraction, self.r, target.r),
        Lerp(fraction, self.g, target.g),
        Lerp(fraction, self.b, target.b),
        Lerp(fraction, self.a, target.a))
end

function meta:ToVector()
    return Vector(self.r / 255, self.g / 255, self.b / 255)
end

FindMetaTable("Vector").ToColor = function(vector)
    return Color(vector.x * 255, vector.y * 255, vector.z * 255)
end

function meta:ToHex(omitAlpha)
    local hex = string.format("#%02x%02x%02x", self.r, self.g, self.b)
    if omitAlpha || self.a == 255 then return hex end
    return hex .. string.format("%02x", self.a)
end

function HexToColor(hex)
    local digits = string.match(hex, "^#?(%x+)$") || ""
    if #digits == 3 || #digits == 4 then
        digits = string.gsub(digits, "%x", "%0%0")
    end

    if #digits != 6 && #digits != 8 then
        error("invalid hex color: " .. hex, 2)
    end

    local components = {}
    for pair in string.gmatch(digits, "%x%x") do
        components[#components + 1] = tonumber(pair, 16)
    end

    return Color(unpack(components))
end

function string.FromColor(color)
    return string.format("%i %i %i %i", color.r, color.g, color.b, color.a)
end

function string.ToColor(text)
    local r, g, b, rest = string.match(text, "(%d+) (%d+) (%d+)(.*)")
    local a = rest && string.match(rest, "^ (%d+)")
    return Color(r || 255, g || 255, b || 255, a || 255)
end

color_white = Color(255, 255, 255)
color_black = Color(0, 0, 0)
color_transparent = Color(255, 255, 255, 0)
