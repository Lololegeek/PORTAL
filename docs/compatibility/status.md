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
| `AddConsoleCommand` | Tested | - |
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
| `CEffectData:GetAngles` | Tested | - |
| `CEffectData:GetAttachment` | Tested | - |
| `CEffectData:GetColor` | Tested | - |
| `CEffectData:GetDamageType` | Tested | - |
| `CEffectData:GetEntIndex` | Tested | - |
| `CEffectData:GetEntity` | Tested | - |
| `CEffectData:GetFlags` | Tested | - |
| `CEffectData:GetHitBox` | Tested | - |
| `CEffectData:GetMagnitude` | Tested | - |
| `CEffectData:GetMaterialIndex` | Tested | - |
| `CEffectData:GetNormal` | Tested | - |
| `CEffectData:GetOrigin` | Tested | - |
| `CEffectData:GetRadius` | Tested | - |
| `CEffectData:GetScale` | Tested | - |
| `CEffectData:GetStart` | Tested | - |
| `CEffectData:GetSurfaceProp` | Tested | - |
| `CEffectData:SetAngles` | Tested | - |
| `CEffectData:SetAttachment` | Tested | - |
| `CEffectData:SetColor` | Tested | - |
| `CEffectData:SetDamageType` | Tested | - |
| `CEffectData:SetEntIndex` | Tested | - |
| `CEffectData:SetEntity` | Tested | - |
| `CEffectData:SetFlags` | Tested | - |
| `CEffectData:SetHitBox` | Tested | - |
| `CEffectData:SetMagnitude` | Tested | - |
| `CEffectData:SetMaterialIndex` | Tested | - |
| `CEffectData:SetNormal` | Tested | - |
| `CEffectData:SetOrigin` | Tested | - |
| `CEffectData:SetRadius` | Tested | - |
| `CEffectData:SetScale` | Tested | - |
| `CEffectData:SetStart` | Tested | - |
| `CEffectData:SetSurfaceProp` | Tested | - |
| `CRecipientFilter:AddAllPlayers` | Tested | - |
| `CRecipientFilter:AddPAS` | Not started | - |
| `CRecipientFilter:AddPVS` | Not started | - |
| `CRecipientFilter:AddPlayer` | Tested | - |
| `CRecipientFilter:AddPlayers` | Tested | - |
| `CRecipientFilter:AddRecipientsByTeam` | Tested | - |
| `CRecipientFilter:GetCount` | Tested | - |
| `CRecipientFilter:GetPlayers` | Tested | - |
| `CRecipientFilter:RemoveAllPlayers` | Tested | - |
| `CRecipientFilter:RemoveMismatchedPlayers` | Tested | - |
| `CRecipientFilter:RemovePAS` | Not started | - |
| `CRecipientFilter:RemovePVS` | Not started | - |
| `CRecipientFilter:RemovePlayer` | Tested | - |
| `CRecipientFilter:RemovePlayers` | Tested | - |
| `CRecipientFilter:RemoveRecipientsByTeam` | Tested | - |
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
| `CompileFile` | Tested | - |
| `CompileString` | Tested | - |
| `ConVarExists` | Tested | - |
| `CreateClientConVar` | Tested | Client only. |
| `CreateConVar` | Tested | - |
| `CreateMaterial` | Not started | - |
| `CurTime` | Tested | Virtual clock. |
| `DeriveGamemode` | Tested | - |
| `EffectData` | Tested | - |
| `Either` | Tested | - |
| `Entity` | Tested | - |
| `Entity:AddEFlags` | Tested | The engine sets none of its own flags, except EFL_KILLME. |
| `Entity:AddEffects` | Tested | Kept; the simulated world draws nothing. |
| `Entity:AddFlags` | Tested | - |
| `Entity:AddSolidFlags` | Tested | Kept; the simulated world has no collisions. |
| `Entity:AddSpawnFlags` | Tested | - |
| `Entity:CallOnRemove` | Tested | - |
| `Entity:CreatedByMap` | Tested | - |
| `Entity:DeleteOnRemove` | Tested | - |
| `Entity:DispatchTraceAttack` | Not started | - |
| `Entity:DontDeleteOnRemove` | Tested | - |
| `Entity:DrawModel` | Not started | - |
| `Entity:DrawShadow` | Tested | Kept; the simulated world draws nothing. |
| `Entity:DropToFloor` | Not started | - |
| `Entity:EmitSound` | Not started | - |
| `Entity:EntIndex` | Tested | - |
| `Entity:Extinguish` | Tested | - |
| `Entity:EyeAngles` | Tested | - |
| `Entity:EyePos` | Tested | - |
| `Entity:FindBodygroupByName` | Not started | - |
| `Entity:Fire` | Not started | - |
| `Entity:FollowBone` | Not started | - |
| `Entity:GetAngles` | Tested | - |
| `Entity:GetAttachment` | Not started | - |
| `Entity:GetBodyGroups` | Not started | - |
| `Entity:GetBodygroup` | Partially implemented | The simulated world has no models: any value is kept. |
| `Entity:GetBodygroupCount` | Not started | - |
| `Entity:GetBodygroupName` | Not started | - |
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
| `Entity:GetEFlags` | Tested | The engine sets none of its own flags, except EFL_KILLME. |
| `Entity:GetEffects` | Tested | Kept; the simulated world draws nothing. |
| `Entity:GetFlags` | Tested | - |
| `Entity:GetForward` | Tested | - |
| `Entity:GetInternalVariable` | Not started | - |
| `Entity:GetKeyValues` | Tested | - |
| `Entity:GetLocalAngles` | Tested | - |
| `Entity:GetLocalPos` | Tested | - |
| `Entity:GetMaterial` | Tested | - |
| `Entity:GetMaxHealth` | Tested | - |
| `Entity:GetModel` | Tested | - |
| `Entity:GetMoveType` | Partially implemented | Kept; entities other than players start at MOVETYPE_NONE. |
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
| `Entity:GetNumBodyGroups` | Not started | - |
| `Entity:GetOwner` | Tested | - |
| `Entity:GetParent` | Tested | - |
| `Entity:GetPhysicsObject` | Not started | - |
| `Entity:GetPos` | Tested | - |
| `Entity:GetRenderFX` | Tested | Kept by the body; the simulated world draws nothing. |
| `Entity:GetRenderMode` | Tested | Kept by the body; the simulated world draws nothing. |
| `Entity:GetRight` | Tested | - |
| `Entity:GetSkin` | Tested | - |
| `Entity:GetSolid` | Not started | - |
| `Entity:GetSolidFlags` | Tested | Kept; the simulated world has no collisions. |
| `Entity:GetSpawnFlags` | Tested | - |
| `Entity:GetTable` | Tested | - |
| `Entity:GetUp` | Tested | - |
| `Entity:GetVar` | Tested | - |
| `Entity:GetVelocity` | Not started | - |
| `Entity:HasSpawnFlags` | Tested | - |
| `Entity:Health` | Tested | - |
| `Entity:Ignite` | Partially implemented | Only the duration is kept: nothing burns and the radius is ignored. |
| `Entity:InstallDataTable` | Tested | - |
| `Entity:IsConstraint` | Tested | True for the constraint classes of the Source SDK. |
| `Entity:IsEFlagSet` | Tested | The engine sets none of its own flags, except EFL_KILLME. |
| `Entity:IsEffectActive` | Tested | Kept; the simulated world draws nothing. |
| `Entity:IsFlagSet` | Tested | - |
| `Entity:IsInWorld` | Partially implemented | Only the bounds of the map are checked, not its walls. |
| `Entity:IsMarkedForDeletion` | Tested | - |
| `Entity:IsNPC` | Partially implemented | Decided from the prefix of the class name. |
| `Entity:IsOnFire` | Tested | - |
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
| `Entity:MapCreationID` | Tested | - |
| `Entity:NextThink` | Partially implemented | Only scripted entities think. |
| `Entity:OBBCenter` | Not started | - |
| `Entity:OBBMaxs` | Not started | - |
| `Entity:OBBMins` | Not started | - |
| `Entity:PhysWake` | Not started | - |
| `Entity:PhysicsInit` | Not started | - |
| `Entity:Remove` | Partially implemented | Takes effect on the next tick of the virtual clock. |
| `Entity:RemoveCallOnRemove` | Tested | - |
| `Entity:RemoveEFlags` | Tested | The engine sets none of its own flags, except EFL_KILLME. |
| `Entity:RemoveEffects` | Tested | Kept; the simulated world draws nothing. |
| `Entity:RemoveFlags` | Tested | - |
| `Entity:RemoveSolidFlags` | Tested | Kept; the simulated world has no collisions. |
| `Entity:RemoveSpawnFlags` | Tested | - |
| `Entity:ResetSequence` | Not started | - |
| `Entity:SetAngles` | Tested | - |
| `Entity:SetBodyGroups` | Partially implemented | Digits only; the simulated world has no models. |
| `Entity:SetBodygroup` | Partially implemented | The simulated world has no models: any value is kept. |
| `Entity:SetCollisionGroup` | Not started | - |
| `Entity:SetColor` | Tested | - |
| `Entity:SetColor4Part` | Tested | - |
| `Entity:SetCreator` | Tested | - |
| `Entity:SetDSP` | Partially implemented | Accepted and not kept: no sound effect is played. |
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
| `Entity:SetMoveType` | Partially implemented | Kept; the simulated world does not move entities. |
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
| `Entity:SetNotSolid` | Tested | Sets FSOLID_NOT_SOLID; the simulated world has no collisions. |
| `Entity:SetOwner` | Tested | - |
| `Entity:SetParent` | Tested | - |
| `Entity:SetPos` | Tested | - |
| `Entity:SetRenderFX` | Tested | Kept by the body; the simulated world draws nothing. |
| `Entity:SetRenderMode` | Tested | Kept by the body; the simulated world draws nothing. |
| `Entity:SetSkin` | Tested | - |
| `Entity:SetSolid` | Not started | - |
| `Entity:SetSolidFlags` | Tested | Kept; the simulated world has no collisions. |
| `Entity:SetSpawnFlags` | Tested | - |
| `Entity:SetTransmitWithParent` | Tested | Kept; every entity is sent. |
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
| `Entity:WaterLevel` | Partially implemented | Always 0: the simulated world has no water. |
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
| `GetConVar` | Tested | - |
| `GetConVarNumber` | Tested | - |
| `GetConVarString` | Tested | - |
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
| `GetHostName` | Tested | - |
| `HSLToColor` | Tested | - |
| `HSVToColor` | Tested | - |
| `HTTP` | Not started | - |
| `HWBToColor` | Tested | - |
| `HexToColor` | Tested | - |
| `IMaterial:SetInt` | Partially implemented | Accepted and not kept: nothing draws. |
| `IncludeCS` | Tested | - |
| `IsColor` | Tested | - |
| `IsEntity` | Tested | - |
| `IsMounted` | Tested | No other game is mounted in the simulated world. |
| `IsTableOfEntitiesValid` | Tested | - |
| `IsValid` | Tested | - |
| `Lerp` | Tested | - |
| `LerpAngle` | Tested | - |
| `LerpVector` | Tested | - |
| `LoadPresets` | Not started | - |
| `LocalPlayer` | Tested | Client only. |
| `LocalToWorld` | Tested | - |
| `Material` | Partially implemented | The material only has a name. |
| `Model` | Tested | Nothing is loaded without a game engine. |
| `Msg` | Tested | - |
| `MsgAll` | Not started | - |
| `MsgC` | Partially implemented | Colors are dropped. |
| `MsgN` | Tested | - |
| `Particle` | Tested | Nothing is loaded without a game engine. |
| `Player` | Tested | - |
| `Player:AccountID` | Tested | - |
| `Player:AddDeaths` | Tested | - |
| `Player:AddFrags` | Tested | - |
| `Player:Alive` | Tested | - |
| `Player:AllowFlashlight` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:Armor` | Tested | - |
| `Player:Ban` | Not started | - |
| `Player:CanUseFlashlight` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:ChatPrint` | Partially implemented | In the simulated world, the message goes to the script output. |
| `Player:ConCommand` | Tested | - |
| `Player:CrosshairDisable` | Tested | Kept by the simulated world. |
| `Player:CrosshairEnable` | Tested | Kept by the simulated world. |
| `Player:Crouching` | Not started | - |
| `Player:Deaths` | Tested | - |
| `Player:DrawViewModel` | Tested | Kept by the simulated world. |
| `Player:DrawWorldModel` | Tested | Kept by the simulated world. |
| `Player:DropWeapon` | Not started | - |
| `Player:EnterVehicle` | Not started | - |
| `Player:ExitVehicle` | Not started | - |
| `Player:Frags` | Tested | - |
| `Player:Freeze` | Tested | - |
| `Player:GetActiveWeapon` | Tested | - |
| `Player:GetAimVector` | Tested | - |
| `Player:GetAmmoCount` | Tested | - |
| `Player:GetAvoidPlayers` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetClassID` | Tested | - |
| `Player:GetCrouchedWalkSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetDuckSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetEyeTrace` | Not started | - |
| `Player:GetEyeTraceNoCursor` | Not started | - |
| `Player:GetGravity` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetHands` | Tested | - |
| `Player:GetHull` | Tested | - |
| `Player:GetHullDuck` | Tested | - |
| `Player:GetInfo` | Tested | Reads the values a host copies into the player. |
| `Player:GetInfoNum` | Tested | Reads the values a host copies into the player. |
| `Player:GetJumpPower` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetLadderClimbSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetMaxArmor` | Tested | - |
| `Player:GetMaxSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetName` | Tested | - |
| `Player:GetNoCollideWithTeammates` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetObserverMode` | Tested | - |
| `Player:GetObserverTarget` | Tested | - |
| `Player:GetPData` | Tested | - |
| `Player:GetPlayerColor` | Tested | - |
| `Player:GetRagdollEntity` | Not started | - |
| `Player:GetRunSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetShootPos` | Tested | - |
| `Player:GetSlowWalkSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetUnDuckSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetUserGroup` | Tested | - |
| `Player:GetVehicle` | Partially implemented | Always NULL: seating a player needs a game engine. |
| `Player:GetViewEntity` | Not started | - |
| `Player:GetViewModel` | Partially implemented | The server creates three predicted_viewmodel entities at the first spawn; on clients they are NULL. |
| `Player:GetWalkSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:GetWeapon` | Tested | - |
| `Player:GetWeaponColor` | Tested | - |
| `Player:GetWeapons` | Tested | - |
| `Player:Give` | Partially implemented | The weapon is created and equipped; no ammunition is given. |
| `Player:GiveAmmo` | Partially implemented | Ammunition types are names or numbers, never converted. |
| `Player:GodDisable` | Tested | - |
| `Player:GodEnable` | Tested | - |
| `Player:HasGodMode` | Tested | - |
| `Player:HasWeapon` | Tested | - |
| `Player:IPAddress` | Tested | - |
| `Player:InVehicle` | Partially implemented | Always false: seating a player needs a game engine. |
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
| `Player:RemoveAllAmmo` | Tested | - |
| `Player:RemoveAmmo` | Tested | - |
| `Player:RemovePData` | Tested | - |
| `Player:ResetHull` | Tested | - |
| `Player:SelectWeapon` | Tested | - |
| `Player:SendLua` | Not started | - |
| `Player:SetAmmo` | Tested | - |
| `Player:SetArmor` | Tested | - |
| `Player:SetAvoidPlayers` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetClassID` | Tested | - |
| `Player:SetCrouchedWalkSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetDeaths` | Tested | - |
| `Player:SetDuckSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetEyeAngles` | Tested | - |
| `Player:SetFrags` | Tested | - |
| `Player:SetGravity` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetHands` | Tested | - |
| `Player:SetHull` | Tested | - |
| `Player:SetHullDuck` | Tested | - |
| `Player:SetJumpPower` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetLadderClimbSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetMaxArmor` | Tested | - |
| `Player:SetMaxSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetNoCollideWithTeammates` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetPData` | Tested | - |
| `Player:SetPlayerColor` | Tested | - |
| `Player:SetRunSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetSlowWalkSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetTeam` | Tested | - |
| `Player:SetUnDuckSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetUserGroup` | Tested | - |
| `Player:SetWalkSpeed` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:SetWeaponColor` | Tested | - |
| `Player:SetupHands` | Tested | - |
| `Player:ShouldDropWeapon` | Tested | Kept by the simulated world; movement is not simulated. |
| `Player:Spectate` | Tested | - |
| `Player:SpectateEntity` | Tested | - |
| `Player:SteamID` | Tested | - |
| `Player:SteamID64` | Tested | - |
| `Player:StripAmmo` | Tested | - |
| `Player:StripWeapon` | Tested | - |
| `Player:StripWeapons` | Tested | - |
| `Player:SwitchToDefaultWeapon` | Tested | - |
| `Player:Team` | Tested | - |
| `Player:TimeConnected` | Tested | - |
| `Player:UnLock` | Not started | - |
| `Player:UnSpectate` | Tested | - |
| `Player:UniqueID` | Tested | - |
| `Player:UserID` | Tested | - |
| `Player:ViewPunch` | Not started | - |
| `PrecacheParticleSystem` | Tested | Nothing is loaded without a game engine. |
| `PrintMessage` | Partially implemented | In the simulated world, the message goes to the script output. |
| `PrintTable` | Tested | - |
| `ProtectedCall` | Tested | Same as pcall: returns true and the results, or false and the error. |
| `RandomPairs` | Tested | - |
| `RealTime` | Partially implemented | Follows the virtual clock instead of real time. |
| `RecipientFilter` | Tested | - |
| `RegisterMetaTable` | Tested | - |
| `RunConsoleCommand` | Tested | - |
| `RunString` | Tested | - |
| `SQLStr` | Tested | - |
| `STNDRD` | Tested | - |
| `SafeRemoveEntity` | Tested | - |
| `SafeRemoveEntityDelayed` | Tested | - |
| `SavePresets` | Not started | - |
| `ServerLog` | Tested | Written to the output; there is no log file. |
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
| `Sound` | Tested | Nothing is loaded without a game engine. |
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
| `Weapon:GetHoldType` | Tested | - |
| `Weapon:GetNextPrimaryFire` | Tested | - |
| `Weapon:GetNextSecondaryFire` | Tested | - |
| `Weapon:SetHoldType` | Tested | Calls SetWeaponHoldType; animations need a game engine. |
| `Weapon:SetNextPrimaryFire` | Tested | - |
| `Weapon:SetNextSecondaryFire` | Tested | - |
| `WorldToLocal` | Tested | - |
| `baseclass.Get` | Tested | - |
| `baseclass.Set` | Tested | - |
| `bf_read:ReadAngle` | Tested | - |
| `bf_read:ReadBool` | Tested | - |
| `bf_read:ReadChar` | Tested | - |
| `bf_read:ReadEntity` | Tested | - |
| `bf_read:ReadFloat` | Tested | - |
| `bf_read:ReadLong` | Tested | - |
| `bf_read:ReadShort` | Tested | - |
| `bf_read:ReadString` | Tested | - |
| `bf_read:ReadVector` | Tested | - |
| `bf_read:ReadVectorNormal` | Tested | - |
| `bf_read:Reset` | Tested | - |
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
| `cam.*` | Not started | The whole library draws or reads input on a game client. |
| `concommand.Add` | Tested | - |
| `concommand.AutoComplete` | Tested | - |
| `concommand.GetTable` | Tested | - |
| `concommand.Remove` | Tested | - |
| `concommand.Run` | Tested | - |
| `cvars.AddChangeCallback` | Tested | - |
| `cvars.Bool` | Tested | - |
| `cvars.GetConVarCallbacks` | Tested | - |
| `cvars.Number` | Tested | - |
| `cvars.OnConVarChanged` | Tested | - |
| `cvars.RemoveChangeCallback` | Tested | - |
| `cvars.String` | Tested | - |
| `debug.getinfo` | Partially implemented | The func and activelines fields are left out. |
| `debug.traceback` | Tested | - |
| `derma.*` | Not started | The whole library draws or reads input on a game client. |
| `engine.ActiveGamemode` | Tested | - |
| `engine.GetAddons` | Partially implemented | Always empty: PORTAL does not list the mounted addons yet. |
| `engine.GetGamemodes` | Tested | Read from the description files of the server. |
| `engine.IsPlayingDemo` | Tested | A simulated client plays no demo. |
| `engine.IsRecordingDemo` | Tested | A simulated client records no demo. |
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
| `ents.GetMapCreatedEntity` | Tested | - |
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
| `game.AddAmmoType` | Tested | Numbers the ammo type from 1; nothing fires a weapon. |
| `game.AddParticles` | Tested | Nothing is loaded without a game engine. |
| `game.CleanUpMap` | Not started | - |
| `game.ConsoleCommand` | Tested | - |
| `game.GetMap` | Tested | - |
| `game.GetWorld` | Tested | - |
| `game.IsDedicated` | Tested | - |
| `game.MaxPlayers` | Tested | - |
| `game.SinglePlayer` | Tested | - |
| `gamemode.Call` | Tested | - |
| `gamemode.Get` | Tested | - |
| `gamemode.Register` | Tested | - |
| `gmod.GetGamemode` | Tested | - |
| `gui.*` | Not started | The whole library draws or reads input on a game client. |
| `hook.Add` | Tested | - |
| `hook.Call` | Tested | Hooks run in insertion order. Garry's Mod does not define an order. |
| `hook.GetTable` | Partially implemented | Returns a copy: changing the table does not change the hooks. |
| `hook.Remove` | Tested | - |
| `hook.Run` | Tested | The gamemode is read from the GAMEMODE global on every call. |
| `http.Fetch` | Not started | - |
| `http.Post` | Not started | - |
| `include` | Partially implemented | Searches next to the requesting file, then from the include root. |
| `input.*` | Not started | The whole library draws or reads input on a game client. |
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
| `language.Add` | Tested | - |
| `language.GetPhrase` | Partially implemented | Only phrases added by scripts are known. |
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
| `mesh.*` | Not started | The whole library draws or reads input on a game client. |
| `module` | Tested | - |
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
| `package.seeall` | Tested | - |
| `physenv.AddSurfaceData` | Not started | - |
| `physenv.GetAirDensity` | Tested | Kept; the simulated world has no physics. |
| `physenv.GetGravity` | Tested | Kept; the simulated world has no physics. |
| `physenv.GetLastSimulationTime` | Not started | - |
| `physenv.GetPerformanceSettings` | Tested | Kept; the simulated world has no physics. |
| `physenv.SetAirDensity` | Tested | Kept; the simulated world has no physics. |
| `physenv.SetGravity` | Tested | Kept; the simulated world has no physics. |
| `physenv.SetPerformanceSettings` | Tested | Kept; the simulated world has no physics. |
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
| `render.*` | Not started | The whole library draws or reads input on a game client. |
| `require` | Tested | - |
| `resource.AddFile` | Tested | The list is kept for the host; nothing is sent. |
| `resource.AddSingleFile` | Tested | The list is kept for the host; nothing is sent. |
| `resource.AddWorkshop` | Tested | The list is kept for the host; nothing is sent. |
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
| `sound.Add` | Tested | Accepted and not kept: nothing plays without an audio device. |
| `sound.Play` | Not started | - |
| `sound.PlayFile` | Not started | - |
| `sql.Begin` | Tested | - |
| `sql.Commit` | Tested | - |
| `sql.IndexExists` | Tested | - |
| `sql.LastError` | Tested | - |
| `sql.Query` | Tested | - |
| `sql.QueryRow` | Tested | - |
| `sql.QueryValue` | Tested | - |
| `sql.SQLStr` | Tested | - |
| `sql.TableExists` | Tested | - |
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
| `surface.*` | Not started | The whole library draws or reads input on a game client. |
| `system.IsLinux` | Tested | The system that runs PORTAL. |
| `system.IsOSX` | Tested | The system that runs PORTAL. |
| `system.IsWindows` | Tested | The system that runs PORTAL. |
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
| `umsg.Angle` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Bool` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Char` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.End` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Entity` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Float` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Long` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.PoolString` | Tested | Strings are always sent whole. |
| `umsg.Short` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Start` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.String` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.Vector` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `umsg.VectorNormal` | Tested | The bits are not those of the engine; the 256-byte limit is. |
| `util.AddNetworkString` | Tested | - |
| `util.CRC` | Tested | - |
| `util.Compress` | Not started | - |
| `util.Decompress` | Not started | - |
| `util.Effect` | Partially implemented | Dispatched effects are kept for the host; drawing them and scripted effects need a game engine. |
| `util.IsInWorld` | Partially implemented | Only the bounds of the map are checked, not its walls. |
| `util.JSONToTable` | Tested | - |
| `util.NetworkIDToString` | Tested | - |
| `util.NetworkStringToID` | Tested | - |
| `util.PointContents` | Not started | - |
| `util.PrecacheModel` | Tested | Nothing is loaded without a game engine. |
| `util.PrecacheSound` | Tested | Nothing is loaded without a game engine. |
| `util.SteamIDFrom64` | Tested | - |
| `util.SteamIDTo64` | Tested | - |
| `util.StringToType` | Tested | - |
| `util.TableToJSON` | Tested | - |
| `util.TraceLine` | Not started | - |
| `vgui.*` | Not started | The whole library draws or reads input on a game client. |
| `weapons.Get` | Tested | - |
| `weapons.GetList` | Tested | - |
| `weapons.GetStored` | Tested | - |
| `weapons.IsBasedOn` | Tested | - |
| `weapons.OnLoaded` | Tested | - |
| `weapons.Register` | Tested | - |
