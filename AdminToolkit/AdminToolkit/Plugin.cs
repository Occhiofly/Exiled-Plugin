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
            Exiled.Events.Handlers.Player.Died += OnDied;
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
            Exiled.Events.Handlers.Player.Died -= OnDied;
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
        }

        private void OnVerified(Exiled.Events.EventArgs.Player.VerifiedEventArgs ev)
        {
            Tracker.PlayerJoinTimes[ev.Player.UserId] = DateTime.Now;
        }

        private void OnDied(Exiled.Events.EventArgs.Player.DiedEventArgs ev)
        {
            // Ignore deaths without a killer (falls, decontamination) and suicides
            if (ev.Attacker == null || ev.Attacker == ev.Player)
                return;

            Tracker.Kills.TryGetValue(ev.Attacker.UserId, out int kills);
            Tracker.Kills[ev.Attacker.UserId] = kills + 1;
        }

        private void OnWaitingForPlayers()
        {
            // A new round is about to start: reset the kill count
            Tracker.Kills.Clear();
        }
    }
}