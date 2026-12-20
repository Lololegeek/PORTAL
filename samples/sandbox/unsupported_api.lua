-- Fails with a compatibility error because the simulated world has no physics.
local prop = ents.Create("prop_physics")
prop:GetPhysicsObject():Wake()
