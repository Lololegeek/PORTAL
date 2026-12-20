-- A money printer: a scripted entity with a network variable that earns money over time.

local ENT = { Type = "anim", PrintName = "Money printer", Interval = 2 }

function ENT:SetupDataTables()
    self:NetworkVar("Int", 0, "Money")
end

function ENT:Initialize()
    self:SetMoney(10)
end

function ENT:Think()
    self:SetMoney(self:GetMoney() + 5)
    self:NextThink(CurTime() + self.Interval)
    return true
end

function ENT:Use(activator)
    print(activator:Nick() .. " takes $" .. self:GetMoney())
    self:SetMoney(0)
end

function ENT:OnRemove()
    print("The printer is gone")
end

scripted_ents.Register(ENT, "money_printer")

-- A better printer only changes what it needs.
scripted_ents.Register({ Type = "anim", Base = "money_printer", Interval = 0.5 }, "fast_printer")

local alice = player.CreateNextBot("Alice")
for _, class in ipairs({ "money_printer", "fast_printer" }) do
    local printer = ents.Create(class)
    printer:Spawn()
    timer.Simple(4, function() printer:Use(alice) end)
    timer.Simple(5, function() printer:Remove() end)
end

timer.Advance(6)
