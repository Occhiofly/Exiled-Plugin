using System;
using Exiled.API.Features;

namespace Goodbye
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "Goodbye";

        public override string Author => "Occhiofly";

        public override Version Version => new Version(1, 0, 0);

        public override void OnEnabled()
        {
            base.OnEnabled();
            Exiled.Events.Handlers.Player.Left += OnLeft;
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
            Exiled.Events.Handlers.Player.Left -= OnLeft;
        }

        private void OnLeft(Exiled.Events.EventArgs.Player.LeftEventArgs ev)
        {
            Map.Broadcast(5, $"<color=red>Goodbye {ev.Player.Nickname}, see you soon!</color>");
        }
    }
}