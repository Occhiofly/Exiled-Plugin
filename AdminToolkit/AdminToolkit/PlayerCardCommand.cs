using CommandSystem;
using Exiled.API.Features;
using RemoteAdmin;
using System;
using System.Linq;
using Exiled.Permissions.Extensions;

namespace AdminToolkit
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class PlayerCardCommand : ICommand
    {
        public string Command => "PlayerCard";

        public string[] Aliases => new string[] { "pc" };

        public string Description => "Displays the player card of a specified player.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {

            if (!sender.CheckPermission("admintoolkit.playercard"))
            {
                response = "You do not have permission to use this command.";
                return false;
            }

            if (arguments.Count == 0)
            {
                response = "Usage: PlayerCard <player>";
                return false;
            }

            Player player = Player.Get(arguments.At(0));

            if (player == null)
            {
                response = $"Player '{arguments.At(0)}' not found.";
                return false;
            }
            int minutesPlayed = 0;
            if (Tracker.PlayerJoinTimes.TryGetValue(player.UserId, out DateTime joined))
            {
                minutesPlayed = (int)(DateTime.Now - joined).TotalMinutes;
            }

            response = $"Player Card for {player.Nickname}:\n" +
                       $"Time played: {minutesPlayed} min\n" +
                       $"User ID: {player.UserId}\n" +
                       $"Role: {player.Role}\n" +
                       $"Health: {player.Health}\n" +
                       $"Position: {player.Position}\n" +
                       $"Inventory: {string.Join(", ", player.Items.Select(item => item.Type))}";
            return true;

        }
    }
}