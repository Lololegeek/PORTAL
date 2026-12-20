local find, sub, concat = string.find, string.sub, table.concat

function string.ToTable(text)
    text = tostring(text)
    local characters = {}
    for i = 1, #text do characters[i] = sub(text, i, i) end
    return characters
end

function string.Explode(separator, text, usePattern)
    if separator == "" then return string.ToTable(text) end

    local parts, count, position = {}, 0, 1

    -- A pattern that matches an empty string would never advance, so there is at most one part per character.
    for _ = 1, #text do
        local first, last = find(text, separator, position, !usePattern)
        if !first then break end

        count = count + 1
        parts[count] = sub(text, position, first - 1)
        position = last + 1
    end

    parts[count + 1] = sub(text, position)
    return parts
end

function string.Split(text, separator)
    return string.Explode(separator, text)
end

function string.Implode(separator, parts)
    return concat(parts, separator)
end
