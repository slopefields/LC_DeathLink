using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LC_DeathLink.Patches;

namespace LC_DeathLink
{
    [BepInPlugin(modGUID, modName, modVersion)]
    public class DeathLinkBase : BaseUnityPlugin
    {
        private const string modGUID = "Jack.DeathLink";

        private const string modName = "DeathLink";

        private const string modVersion = "1.0.4";

        private readonly Harmony harmony = new Harmony(modGUID);

        private static DeathLinkBase Instance;

        internal static ManualLogSource mls;

        private void Awake()
        {
            if ((Object)(object)Instance == (Object)null)
            {
                Instance = this;
            }

            //Create a log source using modGUID for console
            mls = BepInEx.Logging.Logger.CreateLogSource(modGUID);

            //Output load confirmation to console
            mls.LogInfo((object)"Successfully loaded " + modName + " v." + modVersion);

            harmony.PatchAll(typeof(DeathLinkBase));
            harmony.PatchAll(typeof(DeathPatch));
        }
    }
}
