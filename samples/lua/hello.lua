print("PORTAL runtime initialized")

hook.Add("Initialize", "portal_test", function()
    print("GMod hook compatibility works")
end)

hook.Run("Initialize")

timer.Simple(2, function()
    print("Timer executed")
end)

-- timer.Advance is a PORTAL extension: it moves the virtual clock, so the result never depends on real time.
timer.Advance(2)
