using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;

namespace TheRealAirlock
{
    [HarmonyPatch(typeof(Door), "OnPrefabInit")]
    internal class TheRealAirlock_OnPrefabInit
    {
        private static void Postfix(ref Door __instance)
        {
            Debug.Log((object)"Adding door anim override");
            __instance.overrideAnims = new KAnimFile[1]
            {
        Assets.GetAnim((HashedString) "anim_use_remote_kanim")
            };
        }
    }
}
