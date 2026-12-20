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
| `DeriveGamemode` | Tested | - |
| `Either` | Tested | - |
| `Entity` | Tested | - |
| `Entity:AddFlags` | Tested | - |
| `Entity:AddSpawnFlags` | Tested | - |
| `Entity:CallOnRemove` | Tested | - |
| `Entity:DeleteOnRemove` | Not started | - |
| `Entity:DispatchTraceAttack` | Not started | - |
| `Entity:DrawModel` | Not started | - |
| `Entity:DrawShadow` | Not started | - |
| `Entity:DropToFloor` | Not started | - |
| `Entity:EmitSound` | Not started | - |
| `Entity:EntIndex` | Tested | - |
| `Entity:Extinguish` | Not started | - |
| `Entity:EyeAngles` | Tested | - |
| `Entity:EyePos` | Tested | - |
| `Entity:Fire` | Not started | - |
| `Entity:FollowBone` | Not started | - |
| `Entity:GetAngles` | Tested | - |
| `Entity:GetAttachment` | Not started | - |
| `Entity:GetBodygroup` | Not started | - |
| `Entity:GetBonePosition` | Not started | - |
| `Entity:GetChildren` | Tested | - |
| `Entity:GetClass` | Tested | - |
| `Entity:GetCollisionGroup` | Not started | - |
| `Entity:GetColor` | Tested | - |
| `Entity:GetColor4Part` | Tested | - |
| `Entity:GetCreationID` | Tested | - |
| `Entity:GetCreationTime` | Tested | - |
| `Entity:GetCreator` | Tested | - |
| `Entity:GetDTAngle` | Tested | - |
| `Entity:GetDTBool` | Tested | - |
| `Entity:GetDTEntity` | Tested | - |
| `Entity:GetDTFloat` | Tested | - |
| `Entity:GetDTInt` | Tested | - |
| `Entity:GetDTString` | Tested | - |
| `Entity:GetDTVector` | Tested | - |
| `Entity:GetFlags` | Tested | - |
| `Entity:GetForward` | Tested | - |
| `Entity:GetKeyValues` | Tested | - |
| `Entity:GetLocalAngles` | Tested | - |
| `Entity:GetLocalPos` | Tested | - |
| `Entity:GetMaterial` | Tested | - |
| `Entity:GetMaxHealth` | Tested | - |
| `Entity:GetModel` | Tested | - |
| `Entity:GetMoveType` | Not started | - |
| `Entity:GetNW2Angle` | Tested | - |
| `Entity:GetNW2Bool` | Tested | - |
| `Entity:GetNW2Entity` | Tested | - |
| `Entity:GetNW2Float` | Tested | - |
| `Entity:GetNW2Int` | Tested | - |
| `Entity:GetNW2String` | Tested | - |
| `Entity:GetNW2Var` | Tested | - |
| `Entity:GetNW2VarProxy` | Tested | - |
| `Entity:GetNW2VarTable` | Tested | - |
| `Entity:GetNW2Vector` | Tested | - |
| `Entity:GetNWAngle` | Tested | - |
| `Entity:GetNWBool` | Tested | - |
| `Entity:GetNWEntity` | Tested | - |
| `Entity:GetNWFloat` | Tested | - |
| `Entity:GetNWInt` | Tested | - |
| `Entity:GetNWString` | Tested | - |
| `Entity:GetNWVarProxy` | Tested | - |
| `Entity:GetNWVarTable` | Tested | - |
| `Entity:GetNWVector` | Tested | - |
| `Entity:GetName` | Tested | - |
| `Entity:GetNoDraw` | Not started | - |
| `Entity:GetOwner` | Tested | - |
| `Entity:GetParent` | Tested | - |
| `Entity:GetPhysicsObject` | Not started | - |
| `Entity:GetPos` | Tested | - |
| `Entity:GetRight` | Tested | - |
| `Entity:GetSkin` | Tested | - |
| `Entity:GetSolid` | Not started | - |
| `Entity:GetSpawnFlags` | Tested | - |
| `Entity:GetTable` | Tested | - |
| `Entity:GetUp` | Tested | - |
| `Entity:GetVar` | Tested | - |
| `Entity:GetVelocity` | Not started | - |
| `Entity:Health` | Tested | - |
| `Entity:Ignite` | Not started | - |
| `Entity:InstallDataTable` | Tested | - |
| `Entity:IsFlagSet` | Tested | - |
| `Entity:IsMarkedForDeletion` | Tested | - |
| `Entity:IsNPC` | Partially implemented | Decided from the prefix of the class name. |
| `Entity:IsPlayer` | Tested | - |
| `Entity:IsRagdoll` | Partially implemented | Decided from the prefix of the class name. |
| `Entity:IsScripted` | Tested | - |
| `Entity:IsValid` | Tested | - |
| `Entity:IsVehicle` | Partially implemented | Decided from the prefix of the class name. |
| `Entity:IsWeapon` | Partially implemented | Decided from the prefix of the class name. |
| `Entity:IsWorld` | Tested | - |
| `Entity:LocalToWorld` | Tested | - |
| `Entity:LocalToWorldAngles` | Tested | - |
| `Entity:LookupAttachment` | Not started | - |
| `Entity:LookupBone` | Not started | - |
| `Entity:LookupSequence` | Not started | - |
| `Entity:NextThink` | Partially implemented | Only scripted entities think. |
| `Entity:OBBCenter` | Not started | - |
| `Entity:OBBMaxs` | Not started | - |
| `Entity:OBBMins` | Not started | - |
| `Entity:PhysWake` | Not started | - |
| `Entity:PhysicsInit` | Not started | - |
| `Entity:Remove` | Partially implemented | Takes effect on the next tick of the virtual clock. |
| `Entity:RemoveCallOnRemove` | Tested | - |
| `Entity:RemoveFlags` | Tested | - |
| `Entity:RemoveSpawnFlags` | Tested | - |
| `Entity:ResetSequence` | Not started | - |
| `Entity:SetAngles` | Tested | - |
| `Entity:SetBodygroup` | Not started | - |
| `Entity:SetCollisionGroup` | Not started | - |
| `Entity:SetColor` | Tested | - |
| `Entity:SetColor4Part` | Tested | - |
| `Entity:SetCreator` | Tested | - |
| `Entity:SetDTAngle` | Tested | - |
| `Entity:SetDTBool` | Tested | - |
| `Entity:SetDTEntity` | Tested | - |
| `Entity:SetDTFloat` | Tested | - |
| `Entity:SetDTInt` | Tested | - |
| `Entity:SetDTString` | Tested | - |
| `Entity:SetDTVector` | Tested | - |
| `Entity:SetGravity` | Not started | - |
| `Entity:SetHealth` | Tested | - |
| `Entity:SetKeyValue` | Partially implemented | Values are stored, but the game only reacts to `targetname` and `spawnflags`. |
| `Entity:SetLocalAngles` | Tested | - |
| `Entity:SetLocalPos` | Tested | - |
| `Entity:SetMaterial` | Tested | - |
| `Entity:SetMaxHealth` | Tested | - |
| `Entity:SetModel` | Tested | - |
| `Entity:SetModelScale` | Not started | - |
| `Entity:SetMoveType` | Not started | - |
| `Entity:SetNW2Angle` | Tested | - |
| `Entity:SetNW2Bool` | Tested | - |
| `Entity:SetNW2Entity` | Tested | - |
| `Entity:SetNW2Float` | Tested | - |
| `Entity:SetNW2Int` | Tested | - |
| `Entity:SetNW2String` | Tested | - |
| `Entity:SetNW2Var` | Tested | - |
| `Entity:SetNW2VarProxy` | Tested | - |
| `Entity:SetNW2Vector` | Tested | - |
| `Entity:SetNWAngle` | Tested | - |
| `Entity:SetNWBool` | Tested | - |
| `Entity:SetNWEntity` | Tested | - |
| `Entity:SetNWFloat` | Tested | - |
| `Entity:SetNWInt` | Tested | - |
| `Entity:SetNWString` | Tested | - |
| `Entity:SetNWVarProxy` | Tested | - |
| `Entity:SetNWVector` | Tested | - |
| `Entity:SetName` | Tested | - |
| `Entity:SetNoDraw` | Not started | - |
| `Entity:SetOwner` | Tested | - |
| `Entity:SetParent` | Tested | - |
| `Entity:SetPos` | Tested | - |
| `Entity:SetRenderMode` | Not started | - |
| `Entity:SetSkin` | Tested | - |
| `Entity:SetSolid` | Not started | - |
| `Entity:SetSpawnFlags` | Tested | - |
| `Entity:SetTrigger` | Not started | - |
| `Entity:SetUseType` | Not started | - |
| `Entity:SetVar` | Tested | - |
| `Entity:SetVelocity` | Not started | - |
| `Entity:Spawn` | Tested | - |
| `Entity:StopSound` | Not started | - |
| `Entity:TakeDamage` | Not started | - |
| `Entity:TakeDamageInfo` | Not started | - |
| `Entity:TestPVS` | Not started | - |
| `Entity:Use` | Partially implemented | Only scripted entities react. Others raise a compatibility error. |
| `Entity:Visible` | Not started | - |
| `Entity:WorldSpaceCenter` | Not started | - |
| `Entity:WorldToLocal` | Tested | - |
| `Entity:WorldToLocalAngles` | Tested | - |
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
| `GetGlobal2Angle` | Tested | - |
| `GetGlobal2Bool` | Tested | - |
| `GetGlobal2Entity` | Tested | - |
| `GetGlobal2Float` | Tested | - |
| `GetGlobal2Int` | Tested | - |
| `GetGlobal2String` | Tested | - |
| `GetGlobal2Var` | Tested | - |
| `GetGlobal2Vector` | Tested | - |
| `GetGlobalAngle` | Tested | - |
| `GetGlobalBool` | Tested | - |
| `GetGlobalEntity` | Tested | - |
| `GetGlobalFloat` | Tested | - |
| `GetGlobalInt` | Tested | - |
| `GetGlobalString` | Tested | - |
| `GetGlobalVar` | Tested | - |
| `GetGlobalVector` | Tested | - |
| `HSLToColor` | Tested | - |
| `HSVToColor` | Tested | - |
| `HWBToColor` | Tested | - |
| `HexToColor` | Tested | - |
| `IsColor` | Tested | - |
| `IsEntity` | Tested | - |
| `IsTableOfEntitiesValid` | Tested | - |
| `IsValid` | Tested | - |
| `Lerp` | Tested | - |
| `LerpAngle` | Tested | - |
| `LerpVector` | Tested | - |
| `LocalPlayer` | Tested | Client only. |
| `LocalToWorld` | Tested | - |
| `Msg` | Tested | - |
| `MsgAll` | Not started | - |
| `MsgC` | Partially implemented | Colors are dropped. |
| `MsgN` | Tested | - |
| `Player` | Tested | - |
| `Player:AccountID` | Tested | - |
| `Player:AddDeaths` | Tested | - |
| `Player:AddFrags` | Tested | - |
| `Player:Alive` | Tested | - |
| `Player:Armor` | Tested | - |
| `Player:Ban` | Not started | - |
| `Player:ChatPrint` | Partially implemented | In the simulated world, the message goes to the script output. |
| `Player:ConCommand` | Not started | - |
| `Player:Crouching` | Not started | - |
| `Player:Deaths` | Tested | - |
| `Player:DropWeapon` | Not started | - |
| `Player:EnterVehicle` | Not started | - |
| `Player:ExitVehicle` | Not started | - |
| `Player:Frags` | Tested | - |
| `Player:Freeze` | Tested | - |
| `Player:GetActiveWeapon` | Not started | - |
| `Player:GetAimVector` | Tested | - |
| `Player:GetAmmoCount` | Not started | - |
| `Player:GetEyeTrace` | Not started | - |
| `Player:GetEyeTraceNoCursor` | Not started | - |
| `Player:GetInfo` | Not started | - |
| `Player:GetInfoNum` | Not started | - |
| `Player:GetMaxArmor` | Tested | - |
| `Player:GetName` | Tested | - |
| `Player:GetPData` | Not started | - |
| `Player:GetRagdollEntity` | Not started | - |
| `Player:GetRunSpeed` | Not started | - |
| `Player:GetShootPos` | Tested | - |
| `Player:GetUserGroup` | Tested | - |
| `Player:GetVehicle` | Not started | - |
| `Player:GetViewEntity` | Not started | - |
| `Player:GetViewModel` | Not started | - |
| `Player:GetWalkSpeed` | Not started | - |
| `Player:GetWeapon` | Not started | - |
| `Player:GetWeapons` | Not started | - |
| `Player:Give` | Not started | - |
| `Player:GiveAmmo` | Not started | - |
| `Player:GodDisable` | Tested | - |
| `Player:GodEnable` | Tested | - |
| `Player:HasGodMode` | Tested | - |
| `Player:HasWeapon` | Not started | - |
| `Player:IPAddress` | Tested | - |
| `Player:InVehicle` | Not started | - |
| `Player:IsAdmin` | Tested | - |
| `Player:IsBot` | Tested | - |
| `Player:IsConnected` | Tested | - |
| `Player:IsFrozen` | Tested | - |
| `Player:IsFullyAuthenticated` | Tested | - |
| `Player:IsListenServerHost` | Tested | - |
| `Player:IsSuperAdmin` | Tested | - |
| `Player:IsUserGroup` | Tested | - |
| `Player:KeyDown` | Not started | - |
| `Player:KeyPressed` | Not started | - |
| `Player:Kick` | Partially implemented | The reason is ignored. |
| `Player:Kill` | Partially implemented | `DoPlayerDeath` is not called, since it needs damage information. |
| `Player:KillSilent` | Tested | - |
| `Player:LagCompensation` | Not started | - |
| `Player:Lock` | Not started | - |
| `Player:Name` | Tested | - |
| `Player:Nick` | Tested | - |
| `Player:Ping` | Not started | - |
| `Player:PrintMessage` | Partially implemented | In the simulated world, the message goes to the script output. |
| `Player:RemoveAllAmmo` | Not started | - |
| `Player:RemovePData` | Not started | - |
| `Player:SelectWeapon` | Not started | - |
| `Player:SendLua` | Not started | - |
| `Player:SetAmmo` | Not started | - |
| `Player:SetArmor` | Tested | - |
| `Player:SetDeaths` | Tested | - |
| `Player:SetEyeAngles` | Tested | - |
| `Player:SetFrags` | Tested | - |
| `Player:SetHands` | Not started | - |
| `Player:SetJumpPower` | Not started | - |
| `Player:SetMaxArmor` | Tested | - |
| `Player:SetPData` | Not started | - |
| `Player:SetRunSpeed` | Not started | - |
| `Player:SetTeam` | Tested | - |
| `Player:SetUserGroup` | Tested | - |
| `Player:SetWalkSpeed` | Not started | - |
| `Player:SetupHands` | Not started | - |
| `Player:Spectate` | Not started | - |
| `Player:SpectateEntity` | Not started | - |
| `Player:SteamID` | Tested | - |
| `Player:SteamID64` | Tested | - |
| `Player:StripAmmo` | Not started | - |
| `Player:StripWeapon` | Not started | - |
| `Player:StripWeapons` | Not started | - |
| `Player:Team` | Tested | - |
| `Player:TimeConnected` | Tested | - |
| `Player:UnLock` | Not started | - |
| `Player:UnSpectate` | Not started | - |
| `Player:UniqueID` | Tested | - |
| `Player:UserID` | Tested | - |
| `Player:ViewPunch` | Not started | - |
| `PrintMessage` | Partially implemented | In the simulated world, the message goes to the script output. |
| `PrintTable` | Tested | - |
| `RandomPairs` | Tested | - |
| `RealTime` | Partially implemented | Follows the virtual clock instead of real time. |
| `RecipientFilter` | Not started | - |
| `RegisterMetaTable` | Tested | - |
| `RunConsoleCommand` | Not started | - |
| `RunString` | Not started | - |
| `STNDRD` | Tested | - |
| `SafeRemoveEntity` | Tested | - |
| `SafeRemoveEntityDelayed` | Tested | - |
| `SetGlobal2Angle` | Tested | - |
| `SetGlobal2Bool` | Tested | - |
| `SetGlobal2Entity` | Tested | - |
| `SetGlobal2Float` | Tested | - |
| `SetGlobal2Int` | Tested | - |
| `SetGlobal2String` | Tested | - |
| `SetGlobal2Var` | Tested | - |
| `SetGlobal2Vector` | Tested | - |
| `SetGlobalAngle` | Tested | - |
| `SetGlobalBool` | Tested | - |
| `SetGlobalEntity` | Tested | - |
| `SetGlobalFloat` | Tested | - |
| `SetGlobalInt` | Tested | - |
| `SetGlobalString` | Tested | - |
| `SetGlobalVar` | Tested | - |
| `SetGlobalVector` | Tested | - |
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
| `WorldToLocal` | Tested | - |
| `baseclass.Get` | Tested | - |
| `baseclass.Set` | Tested | - |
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
| `engine.ActiveGamemode` | Tested | - |
| `ents.Create` | Partially implemented | In the simulated world, every class exists. |
| `ents.FindAlongRay` | Not started | - |
| `ents.FindByClass` | Tested | - |
| `ents.FindByClassAndParent` | Tested | - |
| `ents.FindByModel` | Tested | - |
| `ents.FindByName` | Tested | - |
| `ents.FindInBox` | Partially implemented | Compares the position of entities, not their size. |
| `ents.FindInCone` | Not started | - |
| `ents.FindInPVS` | Not started | - |
| `ents.FindInSphere` | Partially implemented | Compares the position of entities, not their size. |
| `ents.GetAll` | Tested | - |
| `ents.GetByIndex` | Tested | - |
| `ents.GetCount` | Tested | - |
| `ents.Iterator` | Tested | - |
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
| `game.CleanUpMap` | Not started | - |
| `game.ConsoleCommand` | Not started | - |
| `game.GetMap` | Tested | - |
| `game.GetWorld` | Tested | - |
| `game.IsDedicated` | Tested | - |
| `game.MaxPlayers` | Tested | - |
| `game.SinglePlayer` | Tested | - |
| `gamemode.Call` | Tested | - |
| `gamemode.Get` | Tested | - |
| `gamemode.Register` | Tested | - |
| `gmod.GetGamemode` | Tested | - |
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
| `isentity` | Tested | - |
| `isfunction` | Tested | - |
| `ismatrix` | Partially implemented | Always false, since matrices do not exist yet. |
| `isnumber` | Tested | - |
| `ispanel` | Partially implemented | Always false, since panels do not exist. |
| `isstring` | Tested | - |
| `istable` | Tested | - |
| `isvector` | Tested | - |
| `list.Add` | Tested | - |
| `list.Contains` | Tested | - |
| `list.Get` | Tested | - |
| `list.GetEntry` | Tested | - |
| `list.GetForEdit` | Tested | - |
| `list.GetTable` | Tested | - |
| `list.HasEntry` | Tested | - |
| `list.RemoveEntry` | Tested | - |
| `list.Set` | Tested | - |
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
| `net.Abort` | Tested | - |
| `net.Broadcast` | Tested | - |
| `net.BytesLeft` | Tested | - |
| `net.BytesWritten` | Tested | - |
| `net.Incoming` | Tested | - |
| `net.ReadAngle` | Tested | - |
| `net.ReadBit` | Tested | - |
| `net.ReadBool` | Tested | - |
| `net.ReadColor` | Tested | - |
| `net.ReadData` | Tested | - |
| `net.ReadDouble` | Tested | - |
| `net.ReadEntity` | Tested | - |
| `net.ReadFloat` | Tested | - |
| `net.ReadHeader` | Tested | - |
| `net.ReadInt` | Tested | - |
| `net.ReadMatrix` | Not started | - |
| `net.ReadNormal` | Tested | - |
| `net.ReadPlayer` | Tested | - |
| `net.ReadString` | Tested | - |
| `net.ReadTable` | Tested | - |
| `net.ReadType` | Tested | - |
| `net.ReadUInt` | Tested | - |
| `net.ReadUInt64` | Tested | - |
| `net.ReadVector` | Tested | - |
| `net.Receive` | Tested | - |
| `net.Send` | Tested | - |
| `net.SendOmit` | Tested | - |
| `net.SendPAS` | Not started | - |
| `net.SendPVS` | Not started | - |
| `net.SendToServer` | Tested | Client only. |
| `net.Start` | Tested | - |
| `net.WriteAngle` | Tested | - |
| `net.WriteBit` | Tested | - |
| `net.WriteBool` | Tested | - |
| `net.WriteColor` | Tested | - |
| `net.WriteData` | Tested | - |
| `net.WriteDouble` | Tested | - |
| `net.WriteEntity` | Tested | - |
| `net.WriteFloat` | Tested | - |
| `net.WriteInt` | Tested | - |
| `net.WriteMatrix` | Not started | - |
| `net.WriteNormal` | Tested | - |
| `net.WritePlayer` | Tested | - |
| `net.WriteString` | Tested | - |
| `net.WriteTable` | Tested | - |
| `net.WriteType` | Tested | - |
| `net.WriteUInt` | Tested | - |
| `net.WriteUInt64` | Tested | - |
| `net.WriteVector` | Tested | - |
| `player.CreateNextBot` | Tested | - |
| `player.GetAll` | Tested | - |
| `player.GetBots` | Tested | - |
| `player.GetByAccountID` | Tested | - |
| `player.GetByID` | Tested | - |
| `player.GetBySteamID` | Tested | - |
| `player.GetBySteamID64` | Tested | - |
| `player.GetByUniqueID` | Tested | - |
| `player.GetCount` | Tested | - |
| `player.GetHumans` | Tested | - |
| `player.Iterator` | Tested | - |
| `resource.AddFile` | Not started | - |
| `resource.AddWorkshop` | Not started | - |
| `scripted_ents.Alias` | Tested | - |
| `scripted_ents.Get` | Tested | - |
| `scripted_ents.GetList` | Tested | - |
| `scripted_ents.GetMember` | Tested | - |
| `scripted_ents.GetSpawnable` | Tested | - |
| `scripted_ents.GetStored` | Tested | - |
| `scripted_ents.GetType` | Tested | - |
| `scripted_ents.IsBasedOn` | Tested | - |
| `scripted_ents.OnLoaded` | Tested | - |
| `scripted_ents.Register` | Tested | - |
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
| `team.AddScore` | Tested | - |
| `team.BestAutoJoinTeam` | Tested | - |
| `team.GetAllTeams` | Tested | - |
| `team.GetClass` | Tested | - |
| `team.GetColor` | Tested | - |
| `team.GetName` | Tested | - |
| `team.GetPlayers` | Tested | - |
| `team.GetScore` | Tested | - |
| `team.GetSpawnPoint` | Tested | - |
| `team.GetSpawnPoints` | Tested | - |
| `team.Joinable` | Tested | - |
| `team.NumPlayers` | Tested | - |
| `team.SetClass` | Tested | - |
| `team.SetColor` | Tested | - |
| `team.SetScore` | Tested | - |
| `team.SetSpawnPoint` | Tested | - |
| `team.SetUp` | Tested | - |
| `team.TotalDeaths` | Tested | - |
| `team.TotalFrags` | Tested | - |
| `team.Valid` | Tested | - |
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
| `util.AddNetworkString` | Tested | - |
| `util.Compress` | Not started | - |
| `util.Decompress` | Not started | - |
| `util.Effect` | Not started | - |
| `util.JSONToTable` | Tested | - |
| `util.NetworkIDToString` | Tested | - |
| `util.NetworkStringToID` | Tested | - |
| `util.PrecacheModel` | Not started | - |
| `util.PrecacheSound` | Not started | - |
| `util.SteamIDFrom64` | Tested | - |
| `util.SteamIDTo64` | Tested | - |
| `util.StringToType` | Tested | - |
| `util.TableToJSON` | Tested | - |
| `util.TraceLine` | Not started | - |
| `weapons.Get` | Tested | - |
| `weapons.GetList` | Tested | - |
| `weapons.GetStored` | Tested | - |
| `weapons.IsBasedOn` | Tested | - |
| `weapons.OnLoaded` | Tested | - |
| `weapons.Register` | Tested | - |
