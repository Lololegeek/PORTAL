local floor = math.floor

function string.FormattedTime(seconds, format)
    seconds = seconds || 0
    local whole = floor(seconds)
    local time = {
        h = floor(whole / 3600),
        m = floor(whole / 60) % 60,
        s = whole % 60,
        ms = (seconds - whole) * 1000,
    }

    if !format then return time end
    return string.format(format, time.m, time.s, time.ms)
end

function string.ToMinutesSeconds(seconds)
    return string.FormattedTime(seconds, "%02i:%02i")
end

function string.ToMinutesSecondsMilliseconds(seconds)
    return string.FormattedTime(seconds, "%02i:%02i:%02i")
end

local minute = 60
local hour = 60 * minute
local day = 24 * hour
local units = {
    { name = "second", length = 1, limit = minute },
    { name = "minute", length = minute, limit = hour },
    { name = "hour", length = hour, limit = day },
    { name = "day", length = day, limit = 7 * day },
    { name = "week", length = 7 * day, limit = 365 * day },
    { name = "year", length = 365 * day, limit = math.huge },
}

function string.NiceTime(seconds)
    if seconds == nil then return "a few seconds" end

    local unit = units[#units]
    for _, candidate in ipairs(units) do
        if seconds < candidate.limit then
            unit = candidate
            break
        end
    end

    local count = floor(seconds / unit.length)
    return count .. " " .. unit.name .. (count == 1 && "" || "s")
end

function string.NiceSize(size)
    size = tonumber(size)
    if size <= 0 then return "0" end
    if size < 1e3 then return size .. " Bytes" end
    if size < 1e6 then return math.Round(size / 1e3, 2) .. " KB" end
    if size < 1e9 then return math.Round(size / 1e6, 2) .. " MB" end
    return math.Round(size / 1e9, 2) .. " GB"
end

function string.Comma(number, separator)
    separator = separator == nil && "," || separator
    if !isstring(separator) then
        error("bad argument #2 to 'Comma' (string expected, got " .. type(separator) .. ")", 2)
    elseif string.find(separator, "%d") then
        error("bad argument #2 to 'Comma' (the separator cannot contain digits)", 2)
    end

    local text = number
    if isnumber(number) then
        text = string.gsub(string.gsub(string.format("%f", number), "0+$", ""), "%.$", "")
    end

    local sign, digits, rest = string.match(text, "^(%-?)(%d+)(.*)$")
    if !digits then return text end

    local groups = {}
    for last = #digits, 1, -3 do
        table.insert(groups, 1, string.sub(digits, math.max(last - 2, 1), last))
    end

    return sign .. table.concat(groups, separator) .. rest
end

local suffixes = { "st", "nd", "rd" }

function STNDRD(number)
    local isTeen = number % 100 > 10 && number % 100 < 20
    return !isTeen && suffixes[number % 10] || "th"
end

function string.CardinalToOrdinal(number)
    return number .. STNDRD(number)
end
