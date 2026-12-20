# Compatibility status

This table covers the functions PORTAL knows about. The machine-readable version is
[`catalog.json`](../../compatibility/gmod-api/catalog.json), also shown by `portal compatibility list`.

| Status | Meaning |
| --- | --- |
| Not started | Calling the function raises an explicit compatibility error |
| In development | Being written, not usable |
| Partially implemented | Works, with the differences noted |
| Implemented | Works, without dedicated tests |
| Tested | Works and has automated tests |
| Reference compatible | Compared with a real Garry's Mod server |

No function is reference compatible yet. Functions missing from this table do not exist in the runtime, so calling
them raises a standard "attempt to call a nil value" error.

## Functions

| Function | Status | Notes |
| --- | --- | --- |
| `AccessorFunc` | Tested | - |
| `AddCSLuaFile` | Partially implemented | Lists the file for the host. Nothing is sent yet. |
| `Angle` | Tested | - |
| `Angle:Add` | Tested | - |
| `Angle:Div` | Tested | - |
| `Angle:Forward` | Tested | - |
| `Angle:IsEqualTol` | Tested | - |
| `Angle:IsZero` | Tested | - |
| `Angle:Mul` | Tested | - |
| `Angle:Normalize` | Tested | - |
| `Angle:Random` | Tested | - |
| `Angle:Right` | Tested | - |
| `Angle:RotateAroundAxis` | Tested | - |
| `Angle:Set` | Tested | - |
| `Angle:SetUnpacked` | Tested | - |
| `Angle:SnapTo` | Tested | - |
| `Angle:Sub` | Tested | - |
| `Angle:ToTable` | Tested | - |
| `Angle:Unpack` | Tested | - |
| `Angle:Up` | Tested | - |
| `Angle:Zero` | Tested | - |
| `AngleRand` | Tested | - |
| `Color` | Tested | - |
| `Color:AddBlackness` | Tested | - |
| `Color:AddBrightness` | Tested | - |
| `Color:AddHue` | Tested | - |
| `Color:AddLightness` | Tested | - |
| `Color:AddSaturation` | Tested | - |
| `Color:AddWhiteness` | Tested | - |
| `Color:Copy` | Tested | - |
| `Color:GetBlackness` | Tested | - |
| `Color:GetBrightness` | Tested | - |
| `Color:GetHue` | Tested | - |
| `Color:GetLightness` | Tested | - |
| `Color:GetSaturation` | Tested | - |
| `Color:GetWhiteness` | Tested | - |
| `Color:Lerp` | Tested | - |
| `Color:SetBlackness` | Tested | - |
| `Color:SetBrightness` | Tested | - |
| `Color:SetHue` | Tested | - |
| `Color:SetLightness` | Tested | - |
| `Color:SetSaturation` | Tested | - |
| `Color:SetUnpacked` | Tested | - |
| `Color:SetWhiteness` | Tested | - |
| `Color:ToHSL` | Tested | - |
| `Color:ToHSV` | Tested | - |
| `Color:ToHWB` | Tested | - |
| `Color:ToHex` | Tested | - |
| `Color:ToTable` | Tested | - |
| `Color:ToVector` | Tested | - |
| `Color:Unpack` | Tested | - |
| `ColorAlpha` | Tested | - |
| `ColorRand` | Tested | - |
| `ColorToHSL` | Tested | - |
| `ColorToHSV` | Tested | - |
| `CompileString` | Not started | - |
| `CreateConVar` | Not started | - |
| `CurTime` | Tested | Virtual clock. |
| `DeriveGamemode` | Not started | - |
| `Either` | Tested | - |
| `Entity` | Not started | - |
| `Error` | Tested | - |
| `ErrorNoHalt` | Tested | - |
| `ErrorNoHaltWithStack` | Tested | - |
| `File:Close` | Tested | - |
| `File:EndOfFile` | Tested | - |
| `File:Flush` | Tested | - |
| `File:Read` | Tested | - |
| `File:ReadBool` | Tested | - |
| `File:ReadByte` | Tested | - |
| `File:ReadDouble` | Tested | - |
| `File:ReadFloat` | Tested | - |
| `File:ReadLine` | Tested | - |
| `File:ReadLong` | Tested | - |
| `File:ReadShort` | Tested | - |
| `File:ReadUInt64` | Tested | - |
| `File:ReadULong` | Tested | - |
| `File:ReadUShort` | Tested | - |
| `File:Seek` | Tested | - |
| `File:Size` | Tested | - |
| `File:Skip` | Tested | - |
| `File:Tell` | Tested | - |
| `File:Write` | Tested | - |
| `File:WriteBool` | Tested | - |
| `File:WriteByte` | Tested | - |
| `File:WriteDouble` | Tested | - |
| `File:WriteFloat` | Tested | - |
| `File:WriteLong` | Tested | - |
| `File:WriteShort` | Tested | - |
| `File:WriteUInt64` | Tested | - |
| `File:WriteULong` | Tested | - |
| `File:WriteUShort` | Tested | - |
| `FindMetaTable` | Partially implemented | Knows `Vector`, `Angle`, `Color` and registered types. |
| `Format` | Tested | - |
| `FrameTime` | Tested | Returns the configured tick interval. |
| `GetConVar` | Not started | - |
| `HSLToColor` | Tested | - |
| `HSVToColor` | Tested | - |
| `HWBToColor` | Tested | - |
| `HexToColor` | Tested | - |
| `IsColor` | Tested | - |
| `IsEntity` | Partially implemented | Always false, since entities do not exist yet. |
| `IsTableOfEntitiesValid` | Tested | - |
| `IsValid` | Tested | - |
| `Lerp` | Tested | - |
| `LerpAngle` | Tested | - |
| `LerpVector` | Tested | - |
| `Msg` | Tested | - |
| `MsgAll` | Not started | - |
| `MsgC` | Partially implemented | Colors are dropped. |
| `MsgN` | Tested | - |
| `Player` | Not started | - |
| `PrintMessage` | Not started | - |
| `PrintTable` | Tested | - |
| `RandomPairs` | Tested | - |
| `RealTime` | Partially implemented | Follows the virtual clock instead of real time. |
| `RegisterMetaTable` | Tested | - |
| `RunConsoleCommand` | Not started | - |
| `RunString` | Not started | - |
| `STNDRD` | Tested | - |
| `SortedPairs` | Tested | - |
| `SortedPairsByMemberValue` | Tested | - |
| `SortedPairsByValue` | Tested | - |
| `SysTime` | Implemented | Real time since the runtime was created or reset. |
| `TimedCos` | Tested | - |
| `TimedSin` | Tested | - |
| `TypeID` | Tested | - |
| `Vector` | Tested | - |
| `Vector:Add` | Tested | - |
| `Vector:Angle` | Tested | - |
| `Vector:AngleEx` | Tested | - |
| `Vector:Cross` | Tested | - |
| `Vector:DistToSqr` | Tested | - |
| `Vector:Distance` | Tested | - |
| `Vector:Distance2D` | Tested | - |
| `Vector:Distance2DSqr` | Tested | - |
| `Vector:Div` | Tested | - |
| `Vector:Dot` | Tested | - |
| `Vector:DotProduct` | Tested | - |
| `Vector:GetNegated` | Tested | - |
| `Vector:GetNormal` | Tested | - |
| `Vector:GetNormalized` | Tested | - |
| `Vector:IsEqualTol` | Tested | - |
| `Vector:IsZero` | Tested | - |
| `Vector:Length` | Tested | - |
| `Vector:Length2D` | Tested | - |
| `Vector:Length2DSqr` | Tested | - |
| `Vector:LengthSqr` | Tested | - |
| `Vector:Mul` | Tested | - |
| `Vector:Negate` | Tested | - |
| `Vector:Normalize` | Tested | - |
| `Vector:Random` | Tested | - |
| `Vector:Rotate` | Tested | - |
| `Vector:Set` | Tested | - |
| `Vector:SetUnpacked` | Tested | - |
| `Vector:Sub` | Tested | - |
| `Vector:ToColor` | Tested | - |
| `Vector:ToScreen` | Not started | - |
| `Vector:ToTable` | Tested | - |
| `Vector:Unpack` | Tested | - |
| `Vector:WithinAABox` | Tested | - |
| `Vector:Zero` | Tested | - |
| `VectorRand` | Tested | - |
| `bit.arshift` | Tested | - |
| `bit.band` | Tested | - |
| `bit.bnot` | Tested | - |
| `bit.bor` | Tested | - |
| `bit.bswap` | Tested | - |
| `bit.bxor` | Tested | - |
| `bit.lshift` | Tested | - |
| `bit.rol` | Tested | - |
| `bit.ror` | Tested | - |
| `bit.rshift` | Tested | - |
| `bit.tobit` | Tested | - |
| `bit.tohex` | Tested | - |
| `concommand.Add` | Not started | - |
| `ents.Create` | Not started | - |
| `ents.FindByClass` | Not started | - |
| `ents.FindByName` | Not started | - |
| `ents.FindInBox` | Not started | - |
| `ents.FindInSphere` | Not started | - |
| `ents.GetAll` | Not started | - |
| `ents.GetByIndex` | Not started | - |
| `file.Append` | Tested | - |
| `file.AsyncRead` | Not started | - |
| `file.CreateDir` | Tested | - |
| `file.Delete` | Tested | - |
| `file.Exists` | Tested | - |
| `file.Find` | Tested | - |
| `file.IsDir` | Tested | - |
| `file.Open` | Tested | - |
| `file.Read` | Tested | - |
| `file.Rename` | Tested | - |
| `file.Size` | Tested | - |
| `file.Time` | Tested | - |
| `file.Write` | Tested | - |
| `game.ConsoleCommand` | Not started | - |
| `game.GetMap` | Not started | - |
| `game.MaxPlayers` | Not started | - |
| `hook.Add` | Tested | - |
| `hook.Call` | Tested | Hooks run in insertion order. Garry's Mod does not define an order. |
| `hook.GetTable` | Partially implemented | Returns a copy: changing the table does not change the hooks. |
| `hook.Remove` | Tested | - |
| `hook.Run` | Tested | The gamemode is read from the GAMEMODE global on every call. |
| `http.Fetch` | Not started | - |
| `http.Post` | Not started | - |
| `include` | Partially implemented | Searches next to the requesting file, then from the include root. |
| `isangle` | Tested | - |
| `isbool` | Tested | - |
| `isentity` | Partially implemented | Always false, since entities do not exist yet. |
| `isfunction` | Tested | - |
| `ismatrix` | Partially implemented | Always false, since matrices do not exist yet. |
| `isnumber` | Tested | - |
| `ispanel` | Partially implemented | Always false, since panels do not exist. |
| `isstring` | Tested | - |
| `istable` | Tested | - |
| `isvector` | Tested | - |
| `math.AngleDifference` | Tested | - |
| `math.Approach` | Tested | - |
| `math.ApproachAngle` | Tested | - |
| `math.BSplinePoint` | Tested | - |
| `math.BinToInt` | Tested | - |
| `math.CHSpline` | Tested | - |
| `math.Clamp` | Tested | - |
| `math.CubicBezier` | Tested | - |
| `math.Dist` | Tested | - |
| `math.Distance` | Tested | - |
| `math.DistanceSqr` | Tested | - |
| `math.EaseInOut` | Tested | - |
| `math.Factorial` | Tested | - |
| `math.IntToBin` | Tested | - |
| `math.IsNearlyEqual` | Tested | - |
| `math.Max` | Tested | - |
| `math.Min` | Tested | - |
| `math.NormalizeAngle` | Tested | - |
| `math.QuadraticBezier` | Tested | - |
| `math.Rand` | Tested | - |
| `math.Remap` | Tested | - |
| `math.Round` | Tested | - |
| `math.Sign` | Tested | - |
| `math.SnapTo` | Tested | - |
| `math.TimeFraction` | Tested | - |
| `math.Truncate` | Tested | - |
| `math.calcBSplineN` | Tested | - |
| `math.ease.InBack` | Tested | - |
| `math.ease.InBounce` | Tested | - |
| `math.ease.InCirc` | Tested | - |
| `math.ease.InCubic` | Tested | - |
| `math.ease.InElastic` | Tested | - |
| `math.ease.InExpo` | Tested | - |
| `math.ease.InOutBack` | Tested | - |
| `math.ease.InOutBounce` | Tested | - |
| `math.ease.InOutCirc` | Tested | - |
| `math.ease.InOutCubic` | Tested | - |
| `math.ease.InOutElastic` | Tested | - |
| `math.ease.InOutExpo` | Tested | - |
| `math.ease.InOutQuad` | Tested | - |
| `math.ease.InOutQuart` | Tested | - |
| `math.ease.InOutQuint` | Tested | - |
| `math.ease.InOutSine` | Tested | - |
| `math.ease.InQuad` | Tested | - |
| `math.ease.InQuart` | Tested | - |
| `math.ease.InQuint` | Tested | - |
| `math.ease.InSine` | Tested | - |
| `math.ease.OutBack` | Tested | - |
| `math.ease.OutBounce` | Tested | - |
| `math.ease.OutCirc` | Tested | - |
| `math.ease.OutCubic` | Tested | - |
| `math.ease.OutElastic` | Tested | - |
| `math.ease.OutExpo` | Tested | - |
| `math.ease.OutQuad` | Tested | - |
| `math.ease.OutQuart` | Tested | - |
| `math.ease.OutQuint` | Tested | - |
| `math.ease.OutSine` | Tested | - |
| `math.mod` | Tested | - |
| `net.Broadcast` | Not started | - |
| `net.ReadBool` | Not started | - |
| `net.ReadEntity` | Not started | - |
| `net.ReadFloat` | Not started | - |
| `net.ReadInt` | Not started | - |
| `net.ReadString` | Not started | - |
| `net.ReadTable` | Not started | - |
| `net.ReadUInt` | Not started | - |
| `net.Receive` | Not started | - |
| `net.Send` | Not started | - |
| `net.Start` | Not started | - |
| `net.WriteBool` | Not started | - |
| `net.WriteEntity` | Not started | - |
| `net.WriteFloat` | Not started | - |
| `net.WriteInt` | Not started | - |
| `net.WriteString` | Not started | - |
| `net.WriteTable` | Not started | - |
| `net.WriteUInt` | Not started | - |
| `player.GetAll` | Not started | - |
| `player.GetByID` | Not started | - |
| `player.GetCount` | Not started | - |
| `resource.AddFile` | Not started | - |
| `resource.AddWorkshop` | Not started | - |
| `scripted_ents.Get` | Not started | - |
| `scripted_ents.Register` | Not started | - |
| `sql.Query` | Not started | - |
| `sql.QueryRow` | Not started | - |
| `sql.QueryValue` | Not started | - |
| `sql.SQLStr` | Not started | - |
| `sql.TableExists` | Not started | - |
| `string.CardinalToOrdinal` | Tested | - |
| `string.Comma` | Tested | - |
| `string.EndsWith` | Tested | - |
| `string.Explode` | Tested | - |
| `string.FormattedTime` | Tested | - |
| `string.FromColor` | Tested | - |
| `string.GetChar` | Tested | - |
| `string.GetExtensionFromFilename` | Tested | - |
| `string.GetFileFromFilename` | Tested | - |
| `string.GetPathFromFilename` | Tested | - |
| `string.Implode` | Tested | - |
| `string.Interpolate` | Tested | - |
| `string.JavascriptSafe` | Tested | - |
| `string.Left` | Tested | - |
| `string.NiceName` | Tested | - |
| `string.NiceSize` | Tested | - |
| `string.NiceTime` | Tested | - |
| `string.PatternSafe` | Tested | - |
| `string.Replace` | Tested | - |
| `string.Right` | Tested | - |
| `string.SetChar` | Tested | - |
| `string.Split` | Tested | - |
| `string.StartWith` | Tested | - |
| `string.StartsWith` | Tested | - |
| `string.StripExtension` | Tested | - |
| `string.ToColor` | Tested | - |
| `string.ToMinutesSeconds` | Tested | - |
| `string.ToMinutesSecondsMilliseconds` | Tested | - |
| `string.ToTable` | Tested | - |
| `string.Trim` | Tested | - |
| `string.TrimLeft` | Tested | - |
| `string.TrimRight` | Tested | - |
| `string.gfind` | Tested | - |
| `table.Add` | Tested | - |
| `table.ClearKeys` | Tested | - |
| `table.CollapseKeyValue` | Tested | - |
| `table.Copy` | Tested | - |
| `table.CopyFromTo` | Tested | - |
| `table.Count` | Tested | - |
| `table.DeSanitise` | Tested | - |
| `table.Empty` | Tested | - |
| `table.FindNext` | Tested | - |
| `table.FindPrev` | Tested | - |
| `table.Flip` | Tested | - |
| `table.ForEach` | Tested | - |
| `table.ForceInsert` | Tested | - |
| `table.GetFirstKey` | Tested | - |
| `table.GetFirstValue` | Tested | - |
| `table.GetKeys` | Tested | - |
| `table.GetLastKey` | Tested | - |
| `table.GetLastValue` | Tested | - |
| `table.GetWinningKey` | Tested | - |
| `table.HasValue` | Tested | - |
| `table.Inherit` | Tested | - |
| `table.IsEmpty` | Tested | - |
| `table.IsSequential` | Tested | - |
| `table.KeyFromValue` | Tested | - |
| `table.KeysFromValue` | Tested | - |
| `table.LowerKeyNames` | Tested | - |
| `table.MemberValuesFromKey` | Tested | - |
| `table.Merge` | Tested | - |
| `table.Pack` | Tested | - |
| `table.Random` | Tested | - |
| `table.RemoveByValue` | Tested | - |
| `table.Reverse` | Tested | - |
| `table.Sanitise` | Tested | - |
| `table.Shuffle` | Tested | - |
| `table.SortByKey` | Tested | - |
| `table.SortByMember` | Tested | - |
| `table.SortDesc` | Tested | - |
| `table.ToString` | Tested | - |
| `table.foreach` | Tested | - |
| `table.foreachi` | Tested | - |
| `table.getn` | Tested | - |
| `table.maxn` | Tested | - |
| `table.move` | Tested | - |
| `team.GetName` | Not started | - |
| `team.GetPlayers` | Not started | - |
| `team.SetUp` | Not started | - |
| `timer.Adjust` | Tested | - |
| `timer.Create` | Tested | Runs on a virtual clock that only moves when the host advances it. A timer whose callback fails is removed. |
| `timer.Destroy` | Tested | Deprecated alias of timer.Remove. |
| `timer.Exists` | Tested | - |
| `timer.Pause` | Tested | - |
| `timer.Remove` | Tested | Takes effect immediately instead of on the next frame. |
| `timer.RepsLeft` | Tested | - |
| `timer.Simple` | Tested | A delay of 0 runs after one tick of virtual time. |
| `timer.Start` | Tested | - |
| `timer.Stop` | Tested | - |
| `timer.TimeLeft` | Tested | Negative while the timer is paused or stopped. |
| `timer.Toggle` | Tested | - |
| `timer.UnPause` | Tested | - |
| `tobool` | Tested | - |
| `util.AddNetworkString` | Not started | - |
| `util.Compress` | Not started | - |
| `util.Decompress` | Not started | - |
| `util.Effect` | Not started | - |
| `util.JSONToTable` | Tested | - |
| `util.PrecacheModel` | Not started | - |
| `util.PrecacheSound` | Not started | - |
| `util.TableToJSON` | Tested | - |
| `util.TraceLine` | Not started | - |
| `weapons.Get` | Not started | - |
| `weapons.Register` | Not started | - |
