# ShowLuLu2

## Reduce amount of click needed to make LuLu2 show up.

## Build instruction

Requirements:

- .NET SDK
- .NET Framework 4.7.2 Developer Pack / targeting pack
- The game installed locally, so the project can reference the game's managed DLLs

By default, the project expects the game at:

```text
C:\Program Files (x86)\Steam\steamapps\common\DemonLordJustABlock
```

Build with:

```powershell
dotnet build ShowLuLu2.csproj
```

If your game is installed somewhere else, pass `GameDir`:

```powershell
dotnet build ShowLuLu2.csproj /p:GameDir="X:\path\to\steamapps\common\DemonLordJustABlock"
```

After a successful build, the packaged mod is generated at:

```text
bin\Debug\net472\LocalMods\ShowLuLu2
```

Copy the generated `ShowLuLu2` folder into the game's local mods folder:

```text
%USERPROFILE%\AppData\LocalLow\YuWave\DemonLordJustABlock\LocalMods
```

The final installed layout should look like:

```text
LocalMods\ShowLuLu2\
  mod.json
  CodeMods\
    codemod.json
    ShowLuLu2.dll
    0Harmony.dll
```

Launch the game, open the Mods menu, and enable `ShowLuLu2`.
