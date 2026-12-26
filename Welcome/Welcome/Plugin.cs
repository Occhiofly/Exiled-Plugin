using System;
using Exiled.API.Features;
using Exiled.Events;

namespace Welcome
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "Welcome";
        public override string Author => "Occhiofly";
        public override Version Version => new Version(1, 0, 0);

        public override void OnEnabled()
        {
            base.OnEnabled();
            Exiled.Events.Handlers.Player.Verified += OnVerified;
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
        }

        private void OnVerified(Exiled.Events.EventArgs.Player.VerifiedEventArgs ev)
        {

            ev.Player.Broadcast(5, $"<color=red>Welcome {ev.Player.Nickname} to the server!</color>");
            ev.Player.Broadcast(8, $"<color=blue>Join the server discord: discord.example/yourserver </color>");

        }
    }
}