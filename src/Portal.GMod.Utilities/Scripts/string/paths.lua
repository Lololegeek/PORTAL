local match = string.match

function string.GetPathFromFilename(path)
    return match(path, "^.*[/\\]") || ""
end

function string.GetFileFromFilename(path)
    return match(path, "[^/\\]*$")
end

function string.GetExtensionFromFilename(path)
    return match(path, "%.([^/\\%.]*)$")
end

function string.StripExtension(path)
    return match(path, "^(.*)%.[^/\\%.]*$") || path
end
