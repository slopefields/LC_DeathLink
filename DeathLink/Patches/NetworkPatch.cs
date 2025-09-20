using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameNetcodeStuff;
using LC_DeathLink.Patches;
using StaticNetcodeLib;
using Unity.Netcode;
using UnityEngine;

namespace DeathLink.Patches
{
    internal class NetworkPatch
    {
        [StaticNetcode]
        internal class Networking : MonoBehaviour
        {
            internal static int animationToUse;

            [ClientRpc]
            public static void KillClientRpc(int playerId, CauseOfDeath causeOfDeath)
            {
                StartOfRound instance = StartOfRound.Instance;
                PlayerControllerB val;
                // If playerId is not a real player
                if (playerId > instance.allPlayerScripts.Length)
                {
                    val = null;
                }
                val = instance.allPlayerScripts[playerId];

                if (val != null)
                {
                    val.KillPlayer(Vector3.zero, true, causeOfDeath, 1, Vector3.zero);
                }
            }

            [ClientRpc]
            public static void FillListClientRpc()
            {
                DeathPatch.playersToKill = new List<PlayerControllerB>();
                PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
                foreach (PlayerControllerB player in allPlayerScripts)
                {
                    if (player.isPlayerControlled)
                    {
                        DeathPatch.playersToKill.Add(player);
                    }
                }
            }

            [ServerRpc]
            public static void KillServerRpc(int playerId, CauseOfDeath causeOfDeath)
            {
                StartOfRound instance = StartOfRound.Instance;
                PlayerControllerB player;
                // If playerId is not a real player
                if (playerId > instance.allPlayerScripts.Length)
                {
                    player = null;
                }
                player = instance.allPlayerScripts[playerId];
                if (player != null)
                {
                    player.KillPlayer(Vector3.zero, true, causeOfDeath, 1, Vector3.zero);
                }
            }

            [ServerRpc]
            public static void FillListServerRpc()
            {
                DeathPatch.playersToKill = new List<PlayerControllerB>();
                PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
                foreach (PlayerControllerB player in allPlayerScripts)
                {
                    if (player.isPlayerControlled)
                    {
                        DeathPatch.playersToKill.Add(player);
                    }
                }
            }
        }
    }
}
