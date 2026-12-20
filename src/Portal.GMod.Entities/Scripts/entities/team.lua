team = {}

local defaultColor = Color(255, 255, 100)

-- Scripts can read and change this table through team.GetAllTeams.
local teams = {}

local function toList(value)
    return istable(value) && value || { value }
end

function team.SetUp(index, name, color, isJoinable)
    teams[index] = { Name = name, Color = color, Score = 0, Joinable = isJoinable == nil || isJoinable }
end

team.SetUp(TEAM_CONNECTING, "Joining/Connecting", defaultColor, false)
team.SetUp(TEAM_UNASSIGNED, "Unassigned", defaultColor, false)
team.SetUp(TEAM_SPECTATOR, "Spectator", defaultColor, true)

function team.GetAllTeams()
    return teams
end

function team.Valid(index)
    return teams[index] != nil
end

function team.Joinable(index)
    return team.Valid(index) && teams[index].Joinable
end

function team.GetName(index)
    return team.Valid(index) && teams[index].Name || ""
end

function team.GetColor(index)
    local color = team.Valid(index) && teams[index].Color || defaultColor
    return Color(color.r, color.g, color.b, color.a)
end

function team.SetColor(index, color)
    if !team.Valid(index) then return false end

    teams[index].Color = color
    return color
end

function team.GetClass(index)
    if team.Valid(index) then return teams[index].SelectableClasses end
end

function team.SetClass(index, classes)
    if team.Valid(index) then teams[index].SelectableClasses = toList(classes) end
end

function team.GetSpawnPoint(index)
    if team.Valid(index) then return teams[index].SpawnPointTable end
end

function team.SetSpawnPoint(index, classes)
    if !team.Valid(index) then return end

    teams[index].SpawnPointTable = toList(classes)
    teams[index].SpawnPoints = nil
end

function team.GetSpawnPoints(index)
    local classes = team.GetSpawnPoint(index)
    if !classes then return end

    local info = teams[index]
    if !info.SpawnPoints || #info.SpawnPoints == 0 || !IsTableOfEntitiesValid(info.SpawnPoints) then
        info.SpawnPoints = {}
        for _, class in pairs(classes) do
            table.Add(info.SpawnPoints, ents.FindByClass(class))
        end
    end

    return info.SpawnPoints
end

function team.GetPlayers(index)
    local members = {}
    for _, ply in player.Iterator() do
        if ply:Team() == index then members[#members + 1] = ply end
    end

    return members
end

function team.NumPlayers(index)
    return #team.GetPlayers(index)
end

local function sum(index, method)
    local total = 0
    for _, ply in ipairs(team.GetPlayers(index)) do
        total = total + ply[method](ply)
    end

    return total
end

function team.TotalFrags(index)
    return sum(index, "Frags")
end

function team.TotalDeaths(index)
    return sum(index, "Deaths")
end

local function getScoreName(index)
    return "Team." .. tostring(index) .. ".Score"
end

function team.GetScore(index)
    return GetGlobalInt(getScoreName(index), 0)
end

function team.SetScore(index, score)
    SetGlobalInt(getScoreName(index), score)
end

function team.AddScore(index, score)
    team.SetScore(index, team.GetScore(index) + score)
end

-- Returns the joinable team with the fewest players, and the lowest number in case of a tie.
function team.BestAutoJoinTeam()
    local best, fewest
    for index, info in SortedPairs(teams) do
        local isPredefined = index == TEAM_CONNECTING || index == TEAM_UNASSIGNED || index == TEAM_SPECTATOR
        if info.Joinable && !isPredefined then
            local count = team.NumPlayers(index)
            if !best || count < fewest then best, fewest = index, count end
        end
    end

    return best || TEAM_UNASSIGNED
end
