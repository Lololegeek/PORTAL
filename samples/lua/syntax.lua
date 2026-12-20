// GLua accepts C-style comments and operators.
/* PORTAL translates them
   before compilation. */

for i = 1, 5 do
    if i % 2 == 0 || i == 5 then continue end

    print("odd", i)
end

if 1 != 2 && !false then
    print("operators work")
end
