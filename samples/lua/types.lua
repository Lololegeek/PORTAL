-- Vectors, angles, colors and common helpers.

local spawn = Vector(0, 0, 64)
local target = Vector(300, 400, 64)

print("Distance", spawn:Distance(target))
print("Direction", (target - spawn):GetNormalized())
print("Yaw", math.Round((target - spawn):Angle().y, 2))

local teams = { Police = Color(25, 25, 170), Citizen = Color(20, 150, 20) }
for name, color in SortedPairs(teams) do
    print(name, color:ToHex(), istable(color), IsColor(color))
end

print(string.Comma(1250000), string.NiceTime(5400), string.Implode(", ", string.Explode(" ", "a b c")))
