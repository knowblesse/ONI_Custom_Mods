using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

using HarmonyLib;
using TUNING;

namespace HugeStorage
{
    public class RustDeoxidizerPatch
    {

        [HarmonyPatch(typeof(RustDeoxidizerConfig), "ConfigureBuildingTemplate")]
        private static class RustDeoxidizerConfig_OnSpawn_Patch
        {
            private static void Postfix(GameObject go, Tag prefab_tag)
            {
                Debug.Log("HUGE : In this line");
                ElementConverter elementConverter = go.GetComponent<ElementConverter>();
                Debug.Log("HUGE : eCon " + elementConverter.outputElements[1].outputElementOffset);
                elementConverter.outputElements[1] = new ElementConverter.OutputElement(0.02999997f, SimHashes.ChlorineGas, 348.15f, outputElementOffsety: -5f);
                ElementConverter elementConverter2 = go.GetComponent<ElementConverter>();
                Debug.Log("HUGE : eCon2 " + elementConverter2.outputElements[1].outputElementOffset);
            }
        }
    }

    public class TreePatch
    {

        [HarmonyPatch(typeof(SapTreeConfig), "CreatePrefab")]
        private static class SapTreeConfig_CreatePrefab_Patch
        {
            private static void Postfix(ref GameObject __result)
            {
                Debug.Log("HUGE : " + __result.GetDef<SapTree.Def>());
                __result.GetDef<SapTree.Def>().kcalorieToKGConversionRatio = 1f;
                __result.GetDef<SapTree.Def>().oozeRate = 200f;
                __result.GetDef<SapTree.Def>().massEatRate = 0.2f;
            }
        }
    }
}
