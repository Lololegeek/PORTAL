timer.Create("salary", 10, 3, function()
    print(string.format("t=%d salary paid, %d left", CurTime(), timer.RepsLeft("salary")))
end)

timer.Simple(15, function()
    print(string.format("t=%d pausing", CurTime()))
    timer.Pause("salary")
end)

timer.Advance(60)
print("time left: " .. timer.TimeLeft("salary"))

timer.UnPause("salary")
timer.Advance(60)
print("exists: " .. tostring(timer.Exists("salary")))
