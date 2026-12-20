-- Saves a table as JSON and reads it back. Run it with --data-dir to keep the file.

local spawn = { map = "gm_construct", pos = Vector(1000, 20, 3), angles = Angle(0, 90, 0) }

file.CreateDir("portal_sample")
file.Write("portal_sample/spawn.json", util.TableToJSON(spawn))

local loaded = util.JSONToTable(file.Read("portal_sample/spawn.json", "DATA"))
print(loaded.map, loaded.pos, loaded.angles)
print(#file.Find("portal_sample/*.json", "DATA") .. " file saved")
