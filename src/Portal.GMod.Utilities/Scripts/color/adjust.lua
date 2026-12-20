-- Get, Set and Add methods for one property of a color, expressed in another color space.

local meta = FindMetaTable("Color")

local function define(property, position, read, write, limit)
    meta["Get" .. property] = function(self)
        return (select(position, read(self)))
    end

    meta["Set" .. property] = function(self, value)
        local components = { read(self) }
        components[position] = limit(value)
        local changed = write(unpack(components))
        self.r, self.g, self.b = changed.r, changed.g, changed.b
    end

    meta["Add" .. property] = function(self, amount)
        self["Set" .. property](self, self["Get" .. property](self) + amount)
    end
end

local function wrapHue(hue) return hue % 360 end
local function clampFraction(value) return math.Clamp(value, 0, 1) end

define("Hue", 1, meta.ToHSV, HSVToColor, wrapHue)
define("Saturation", 2, meta.ToHSV, HSVToColor, clampFraction)
define("Brightness", 3, meta.ToHSV, HSVToColor, clampFraction)
define("Lightness", 3, meta.ToHSL, HSLToColor, clampFraction)
define("Whiteness", 2, meta.ToHWB, HWBToColor, clampFraction)
define("Blackness", 3, meta.ToHWB, HWBToColor, clampFraction)
