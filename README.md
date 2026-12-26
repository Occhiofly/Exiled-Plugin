# Exiled-Plugin

A collection of plugins for **SCP: Secret Laboratory**, designed for SP and RP servers.
They are built with [EXILED](https://github.com/ExMod-Team/EXILED).

## Available plugins

- **[Welcome](Welcome/)**: shows a red welcome message with the player's name, then a blue invite to your Discord server. The invite link is a placeholder: change it in `Plugin.cs` before building.

## Installation

1. Install EXILED (9.15.3 or newer) on your server.
2. Open the plugin solution in Visual Studio, restore the NuGet packages and build it in `Release` mode.
3. Copy the plugin `.dll` from `bin/Release` into the EXILED `Plugins` folder.
4. Restart the server.

## License

[MIT](LICENSE): you can use and modify the code, as long as you keep the author's name.
