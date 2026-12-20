local converters = {
    vector = Vector,
    angle = Angle,
    float = tonumber,
    int = function(text) return math.Round(tonumber(text) || 0) end,
    bool = tobool,
    string = tostring,
}

function util.StringToType(text, typeName)
    local convert = converters[typeName:lower()]
    if convert then return convert(text) end

    MsgN("util.StringToType: unknown type \"", typeName, "\"!")
end
