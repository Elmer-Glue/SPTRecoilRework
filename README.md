# SPT Recoil Rework (Legacy), ported to SPT 5.0

Built against SPT 5.0 assemblies. See `CHANGELOG.md` for changes and known limitations.

## Install
Copy `BepInEx` and `SPT_Runtime` from the release zip into your SPT 5.0 folder.
Remove the 4.1 version first. To keep old settings, copy `com.pein.camerarecoilmod.cfg` into `BepInEx\config`.

## Build
Needs the .NET 10 SDK. Launch the game once first so `BepInEx\interop` exists.

    dotnet build Client -c Release -p:SPTPath="D:\SPT"
    dotnet build Server -c Release -p:SPTRuntime="D:\SPT\SPT_Runtime"

The server mod needs `Server\config` next to its DLL.
