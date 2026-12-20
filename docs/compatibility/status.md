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
| `AddCSLuaFile` | Not started | - |
| `Angle` | Not started | - |
| `Color` | Not started | - |
| `CreateConVar` | Not started | - |
| `CurTime` | Tested | Virtual clock. |
| `Entity` | Not started | - |
| `FrameTime` | Tested | Returns the configured tick interval. |
| `GetConVar` | Not started | - |
| `IsValid` | Tested | - |
| `Player` | Not started | - |
| `RealTime` | Partially implemented | Follows the virtual clock instead of real time. |
| `SysTime` | Implemented | Real time since the runtime was created or reset. |
| `Vector` | Not started | - |
| `concommand.Add` | Not started | - |
| `ents.Create` | Not started | - |
| `ents.FindByClass` | Not started | - |
| `ents.FindInSphere` | Not started | - |
| `ents.GetAll` | Not started | - |
| `file.Exists` | Not started | - |
| `file.Find` | Not started | - |
| `file.IsDir` | Not started | - |
| `file.Read` | Not started | - |
| `hook.Add` | Tested | - |
| `hook.Call` | Tested | Hooks run in insertion order. Garry's Mod does not define an order. |
| `hook.GetTable` | Partially implemented | Returns a copy: changing the table does not change the hooks. |
| `hook.Remove` | Tested | - |
| `hook.Run` | Tested | The gamemode is read from the GAMEMODE global on every call. |
| `include` | Partially implemented | Searches next to the requesting file, then from the include root. Realms are not handled. |
| `net.Broadcast` | Not started | - |
| `net.Receive` | Not started | - |
| `net.Send` | Not started | - |
| `net.Start` | Not started | - |
| `player.GetAll` | Not started | - |
| `player.GetByID` | Not started | - |
| `player.GetCount` | Not started | - |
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
| `util.AddNetworkString` | Not started | - |
