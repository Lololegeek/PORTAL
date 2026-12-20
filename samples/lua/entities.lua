-- Entities and players live in a simulated world: they have positions, owners and teams, but no physics.

TEAM_BUILDERS = 1
team.SetUp(TEAM_BUILDERS, "Builders", Color(80, 160, 255))

hook.Add("PlayerInitialSpawn", "JoinTeam", function(ply)
    ply:SetTeam(TEAM_BUILDERS)
    ply:SetNWInt("money", 500)
    print(ply:Nick() .. " joined the " .. team.GetName(ply:Team()))
end)

local alice = player.CreateNextBot("Alice")
alice:SetPos(Vector(100, 0, 0))

local crate = ents.Create("prop_physics")
crate:SetModel("models/props_junk/wood_crate001a.mdl")
crate:SetPos(alice:GetPos() + Vector(0, 50, 0))
crate:SetOwner(alice)
crate:Spawn()
crate:CallOnRemove("refund", function(entity, amount)
    local owner = entity:GetOwner()
    owner:SetNWInt("money", owner:GetNWInt("money") + amount)
    owner:ChatPrint("You got " .. amount .. " back")
end, 25)

print(crate:GetClass(), crate:GetOwner())

-- The view models of players are not counted: they only hold what the player sees.
local near = 0
for _, entity in ipairs(ents.FindInSphere(alice:GetPos(), 60)) do
    if entity:GetClass() ~= "predicted_viewmodel" then near = near + 1 end
end
print(near .. " entities near Alice")

-- Entities are removed on the next tick, and then become NULL.
crate:Remove()
print(IsValid(crate), crate:IsMarkedForDeletion())
timer.Advance(0.1)
print(IsValid(crate), crate)
print(alice:GetNWInt("money"))
