-- Player methods built on those of the host.

local playerMeta = FindMetaTable("Player")

playerMeta.Name = playerMeta.Nick
playerMeta.GetName = playerMeta.Nick

function playerMeta:GetUserGroup()
    return self:GetNWString("UserGroup", "user")
end

function playerMeta:IsUserGroup(group)
    return self:IsValid() && self:GetUserGroup() == group
end

function playerMeta:IsSuperAdmin()
    return self:IsUserGroup("superadmin")
end

function playerMeta:IsAdmin()
    return self:IsSuperAdmin() || self:IsUserGroup("admin")
end

function playerMeta:IsFrozen()
    return self:IsFlagSet(FL_FROZEN)
end

function playerMeta:HasGodMode()
    return self:IsFlagSet(FL_GODMODE)
end

if SERVER then
    function playerMeta:SetUserGroup(group)
        self:SetNWString("UserGroup", group)
    end

    function playerMeta:Freeze(isFrozen)
        if isFrozen then
            self:AddFlags(FL_FROZEN)
        else
            self:RemoveFlags(FL_FROZEN)
        end
    end

    function playerMeta:GodEnable()
        self:AddFlags(FL_GODMODE)
    end

    function playerMeta:GodDisable()
        self:RemoveFlags(FL_GODMODE)
    end

    -- Replaces the hands of the player. The scripted gmod_hands entity sets itself up; spectators use the hands of
    -- the player they watch.
    function playerMeta:SetupHands(spectated)
        local old = self:GetHands()
        if IsValid(old) then old:Remove() end

        local hands = ents.Create("gmod_hands")
        if IsValid(hands) then
            hands:DoSetup(self, spectated)
            hands:Spawn()
        end
    end

    -- The weapon that the client chose with cl_defaultweapon, if the player has it.
    function playerMeta:SwitchToDefaultWeapon()
        local class = self:GetInfo("cl_defaultweapon")
        if self:HasWeapon(class) then
            self:SelectWeapon(class)
        end
    end
end
