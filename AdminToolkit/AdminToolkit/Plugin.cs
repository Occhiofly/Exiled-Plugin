using System;
using Exiled.API.Features;

namespace AdminToolkit
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "AdminToolkit";
        public override string Author => "Occhiofly";
        public override Version Version => new Version(1, 0, 0);
    }
}