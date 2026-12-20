local sub, gsub, match, upper = string.sub, string.gsub, string.match, string.upper

function string.Left(text, count) return sub(text, 1, count) end
function string.Right(text, count) return sub(text, -count) end
function string.GetChar(text, index) return sub(text, index, index) end

function string.SetChar(text, index, replacement)
    return sub(text, 0, index - 1) .. replacement .. sub(text, index + 1)
end

function string.StartsWith(text, prefix)
    return sub(text, 1, #prefix) == prefix
end

string.StartWith = string.StartsWith

function string.EndsWith(text, suffix)
    return suffix == "" || sub(text, -#suffix) == suffix
end

function string.Replace(text, search, replacement)
    return string.Implode(replacement, string.Split(text, search))
end

function string.PatternSafe(text)
    return (gsub(gsub(text, "[%(%)%.%%%+%-%*%?%[%]%^%$]", "%%%0"), "%z", "%%z"))
end

local function trimmer(prefix, suffix)
    return function(text, characters)
        local class = characters && string.PatternSafe(characters) || "%s"
        return match(text, (gsub(prefix .. suffix, "@", function() return class end))) || text
    end
end

string.Trim = trimmer("^@*(.-)", "@*$")
string.TrimLeft = trimmer("^@*", "(.-)$")
string.TrimRight = trimmer("^(.-)", "@*$")

-- "{name}" is replaced by the matching field, and left alone if there is none.
function string.Interpolate(text, values)
    return (gsub(text, "{([%a_][%w_]*)}", values))
end

local namedEscapes = { ["\0"] = "\\x00", ["\b"] = "\\b", ["\t"] = "\\t", ["\n"] = "\\n", ["\v"] = "\\v", ["\f"] = "\\f", ["\r"] = "\\r" }

function string.JavascriptSafe(text)
    text = gsub(text, "[\\\"'`${}]", "\\%0")
    text = gsub(text, "[%z\b\t\n\v\f\r]", namedEscapes)

    -- U+2028 and U+2029 end a line in JavaScript.
    return (gsub(text, "\226\128[\168\169]", "\\%0"))
end

-- "my_coolThing" becomes "My cool Thing". Runs of capitals stay together.
function string.NiceName(name)
    local words = {}
    for _, part in ipairs(string.Split(string.Replace(name, "_", " "), " ")) do
        local start = 1
        for i = 2, #part do
            local word = sub(part, start, i - 1)
            local character = sub(part, i, i)
            if character == upper(character) && word != upper(word) then
                words[#words + 1] = word
                start = i
            end
        end

        words[#words + 1] = sub(part, start)
    end

    local result = table.concat(words, " ")
    return upper(sub(result, 1, 1)) .. sub(result, 2)
end
