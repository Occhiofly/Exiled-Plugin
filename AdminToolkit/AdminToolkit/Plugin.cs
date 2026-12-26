using System;
using Exiled.API.Features;

namespace AdminToolkit
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "AdminToolkit";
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
            Tracker.PlayerJoinTimes[ev.Player.UserId] = DateTime.Now;
        }
    }
}