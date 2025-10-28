using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace TheRealAirlock
{
    [HarmonyPatch(typeof(SpeedControlScreen), "OnChanged")]
    internal static class SpeedControl
    {
        private static bool Prefix(SpeedControlScreen __instance)
        {
            if (__instance.IsPaused)
                Time.timeScale = 0.0f;
            else if (__instance.GetSpeed() == 0)
                Time.timeScale = 1f;
            else if (__instance.GetSpeed() == 1)
                Time.timeScale = 5f;
            else if (__instance.GetSpeed() == 2)
                Time.timeScale = 10f;
            return false;
        }
    }
}
