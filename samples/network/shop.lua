-- A shop: the client asks for an item, and the server tells everyone who bought it.
-- portal runtime run samples/network/shop.lua --clients --player Al --player Bo --advance 0.1

if SERVER then
    util.AddNetworkString("buy")
    util.AddNetworkString("bought")
    net.Receive("buy", function(_, ply)
        local item = net.ReadString()
        print(ply:Nick() .. " buys " .. item)
        net.Start("bought") net.WriteString(item) net.WriteEntity(ply) net.Broadcast()
    end)
else
    net.Receive("bought", function() print(net.ReadString(), net.ReadEntity(), net.BytesLeft()) end)
    print(LocalPlayer())
    timer.Simple(0, function()
        net.Start("buy") net.WriteString(LocalPlayer():Nick() .. "'s hat") net.SendToServer()
    end)
end
