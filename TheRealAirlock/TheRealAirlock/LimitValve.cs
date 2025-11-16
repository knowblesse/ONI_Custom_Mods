using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace TheRealAirlock
{

    [HarmonyPatch(typeof(LimitValve), "OnSpawn")]
    internal static class LimitValue_OnSpawn_Patch
    {
        private static void Postfix(LimitValve __instance)
        {
            Debug.Log((object)"JJJ Changing limit valve setting...");
            __instance.maxLimitKg = 10000f;
            Debug.Log((object)"JJJ Changed");
        }
    }

    [HarmonyPatch(typeof(LimitValveTuning), "GetDefaultSlider")]
    internal static class LimitValveTuning_Patch
    {
        private static void Postfix(ref NonLinearSlider.Range[] __result)
        {
            Debug.Log((object)"JJJ Changing limit valve slider setting...");
            __result = new NonLinearSlider.Range[3]
            {
                    new NonLinearSlider.Range(40f, 100f),
                    new NonLinearSlider.Range(30f, 2000f),
                    new NonLinearSlider.Range(30f, 10000f)
            };
            Debug.Log((object)"JJJ Changed");
        }
    }
}
