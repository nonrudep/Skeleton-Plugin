using System;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using PlayerRoles;

namespace SkeletonSpawnPlugin
{
    public class MainPlugin : Plugin<Config>
    {
        public override string Author => "Rude";
        public override string Name => "SkeletonSpawnPlugin";
        public override Version Version => new Version(1, 0, 0);

        private bool skeletonSpawnedThisRound;
        private static readonly System.Random Random = new System.Random();

        public override void OnEnabled()
        {
            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
            Exiled.Events.Handlers.Player.ChangingRole += OnChangingRole;
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
            Exiled.Events.Handlers.Player.ChangingRole -= OnChangingRole;
            base.OnDisabled();
        }

        private void OnRoundStarted()
        {
            skeletonSpawnedThisRound = false;
        }

        private void OnChangingRole(ChangingRoleEventArgs ev)
        {
            if (skeletonSpawnedThisRound || Player.List.Count < Config.MinPlayers)
                return;

            if (ev.NewRole != RoleTypeId.Scp3114 &&
                ev.NewRole.GetTeam() == Team.SCPs &&
                ev.NewRole != RoleTypeId.Scp0492 &&
                Random.Next(0, 100) <= Config.SpawnChance)
            {
                ev.NewRole = RoleTypeId.Scp3114;
                skeletonSpawnedThisRound = true;

                if (Config.Debug)
                    Log.Debug($"Игрок {ev.Player.Nickname} стал SCP-3114 при смене роли");
            }
        }
    }

    public class Config : Exiled.API.Interfaces.IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public int MinPlayers { get; set; } = 5;
        public float SpawnChance { get; set; } = 10f;
    }
}
