using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BepInEx.Logging;
using GameNetcodeStuff;
using HarmonyLib;
using StaticNetcodeLib;
using Unity.Netcode;
using UnityEngine;
using static DeathLink.Patches.NetworkPatch;

namespace LC_DeathLink.Patches
{
    internal class DeathPatch
    {
        internal static List<PlayerControllerB> playersToKill = new List<PlayerControllerB>();

        [HarmonyPatch(typeof(StartOfRound), "StartGame")]
        [HarmonyPrefix]
        private static void LandShipPatch()
        {
            Networking.FillListClientRpc();
            Networking.FillListServerRpc();
        }

        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        [HarmonyPrefix]
        private static void KillPostfix(PlayerControllerB __instance)
        {
            List<PlayerControllerB> list = new List<PlayerControllerB>(playersToKill);
            DeathLinkBase.mls.LogInfo("Number of players to kill = " + list.Count);
            if (list.Count == 0)
            {
                DeathLinkBase.mls.LogError((object)"No players to kill");
            }
            foreach (PlayerControllerB item in list)
            {
                playersToKill.Remove(item);
                if (!item.isPlayerDead && item.isHostPlayerObject)
                {
                    DeathLinkBase.mls.LogInfo("Called kill method on host: " + item.playerUsername);
                    Networking.KillServerRpc((int)item.playerClientId, item.causeOfDeath);
                }
                else if (!item.isPlayerDead && item.IsClient)
                {
                    DeathLinkBase.mls.LogInfo("Called kill method on client: " + item.playerUsername);
                    Networking.KillClientRpc((int)item.playerClientId, item.causeOfDeath);
                }
            }
        }

        internal class Override
        {
            [HarmonyPatch(typeof(PlayerControllerB), "AllowPlayerDeath")]
            [HarmonyPrefix]
            private static bool AllowPlayerDeathPatch()
            {
                return true;
            }
        }
    }
}