# Exiled-Plugin

A collection of plugins for **SCP: Secret Laboratory**, designed for SP and RP servers.
They are built with [EXILED](https://github.com/ExMod-Team/EXILED).

## Available plugins

- **[Welcome](Welcome/)**: shows a red welcome message with the player's name, then a blue invite to your Discord server. The invite link is a placeholder: change it in `Plugin.cs` before building.
- **[AdminToolkit](AdminToolkit/)**: a tool for moderators. The Remote Admin command `playercard <player>` (alias `pc`) shows time on the server, kills in the current round, user ID, role, health, position and inventory. It requires the `admintoolkit.playercard` permission.
- **[Goodbye](Goodbye/)**: when a player leaves, everyone else sees a red goodbye message with their name.

## Installation

1. Install EXILED (9.15.3 or newer) on your server.
2. Open the plugin solution in Visual Studio and restore the NuGet packages.
3. AdminToolkit also needs `Mirror.dll`, `UnityEngine.CoreModule.dll` and `UnityEngine.PhysicsModule.dll` from the dedicated server folder `SCPSL_Data/Managed`: if your server is installed in a different path, add these references again.
4. Build in `Release` mode.
5. Copy the plugin `.dll` from `bin/Release` (AdminToolkit: `bin/Release/net48`) into the EXILED `Plugins` folder.
6. For AdminToolkit, add `admintoolkit.playercard` to your moderator group in EXILED's `permissions.yml`.
7. Restart the server.

## License

[MIT](LICENSE): you can use and modify the code, as long as you keep the author's name.
