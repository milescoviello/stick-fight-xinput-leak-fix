# Stick Fight XInput Leak Fix

A [BepInEx 5](https://github.com/BepInEx/BepInEx) plugin that fixes a memory leak in **Stick Fight: The Game**. Without it, the game's memory grows by roughly 30 to 45 MB for every hour it runs, whether or not a controller is plugged in. With it, memory stays flat.

## The bug

The game reads gamepads through XInputDotNet, and its `GamePad.GetState` allocates a 16-byte buffer on every call and never frees it:

```csharp
public static GamePadState GetState(PlayerIndex playerIndex)
{
    IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GamePadState.RawState)));
    uint num = Imports.XInputGamePadGetState((uint)playerIndex, intPtr);
    GamePadState.RawState rawState = (GamePadState.RawState)Marshal.PtrToStructure(intPtr, typeof(GamePadState.RawState));
    return new GamePadState(num == 0, rawState);   // intPtr is never freed
}
```

InControl's XInput thread calls it for all four pad slots, then sleeps 16 ms, so it runs 250 times a second for as long as the game is open: in menus, in matches, and with no controller connected.

The plugin adds `Marshal.FreeHGlobal` before the method returns (a Harmony transpiler). The state has already been copied out by then, so nothing else changes.

## Measurements

Idle game, nothing else running in it. The leaked blocks are 16-byte allocations, 32 bytes each with the heap's overhead.

| Setup | Without the fix | With the fix |
|---|---|---|
| Windows 11, current Steam build (64-bit), title screen, private memory over 7.5 min | +44.6 MB/h | +19.4 MB/h |
| Linux, Proton, headless dedicated server (32-bit build), leaked heap blocks | 249 per second (about 28 MB/h), at 15 fps and at 39 fps alike | 0 per second (-3 blocks in 241 s) |
| Same server, unmodified game with no mods at all | 250 per second | |
| Same server, game's XInput DLL removed | 0 per second | |

After 3 hours 17 minutes, one idle server process held 2.95 million of these blocks, about 94 MB.

The Linux numbers count the leaked blocks directly. The Windows numbers are the process's private memory, which also moves for other reasons over a short run: the fix took about 25 MB/h off it, which is what 250 leaked 32-byte blocks a second come to (about 29 MB/h). Both Windows runs were measured after the game had been idle at the title screen for 9 minutes.

For a normal play session this is small: an extra 100 MB or so after a few hours. It adds up for long sessions and for servers that keep the game running for days.

## Install

1. Install BepInEx 5 into the game folder (the x64 build for the current Steam version of the game).
2. Download `StickFightXInputLeakFix.dll` from the [latest release](../../releases/latest) (its SHA-256 is in the release notes) and put it in `BepInEx/plugins`.
3. On Linux (Proton), set the game's launch options to `WINEDLLOVERRIDES="winhttp=n,b" %command%` so BepInEx loads.

`BepInEx/LogOutput.log` then shows:

```
[Info   :Stick Fight XInput Leak Fix] GamePad.GetState frees its buffer now (stock leak: 16 bytes per pad read, ~28 MB an hour).
```

It works next to other mods. If the method already frees its buffer (another copy of this fix ran first, or a game update fixed it), the plugin leaves it alone.

## Build

Put `BepInEx.dll` and `0Harmony.dll` (from `BepInEx/core`) and `UnityEngine.dll` (from `StickFight_Data/Managed`) in `refs/`, then:

```sh
dotnet build -c Release
```

The plugin is `bin/Release/StickFightXInputLeakFix.dll`. It targets .NET 3.5 and runs on both the 32-bit and 64-bit game.

## License

MIT
