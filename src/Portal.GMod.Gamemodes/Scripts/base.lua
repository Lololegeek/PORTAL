-- The base gamemode of a server directory that does not have one. It defines the functions that derived gamemodes
-- call on their BaseClass, and changes nothing.

GM.Name = "Base"
GM.Author = "PORTAL"
GM.TeamBased = false

local events = {
    "Initialize", "InitPostEntity", "Think", "Tick", "ShutDown", "OnGamemodeLoaded", "PostGamemodeLoaded",
    "OnReloaded", "CreateTeams", "OnEntityCreated", "EntityRemoved", "PlayerConnect", "PlayerAuthed",
    "PlayerInitialSpawn", "PlayerSpawn", "PlayerDisconnected", "PlayerDeath", "PlayerSilentDeath", "PostPlayerDeath",
}

for _, name in ipairs(events) do
    GM[name] = function() end
end
