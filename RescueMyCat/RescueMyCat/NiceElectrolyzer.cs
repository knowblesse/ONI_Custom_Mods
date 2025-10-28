using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace RescueMyCat
{
    [HarmonyPatch(typeof(Electrolyzer), "OnSpawn")]
    internal class NiceElectrolyzer
    {
        private static void Postfix(Electrolyzer __instance, ElementConverter ___emitter)
        {
            try
            {
                Debug.Log("KNOWBLESSE : electrolyzer detected. ");
                CellOffset cellOffset = new CellOffset(0, 1);
                Debug.Log("KNOWB : " + ___emitter.outputElements[0].minOutputTemperature);
                if (___emitter.outputElements.Length == 2)
                {
                    ___emitter.outputElements[0].minOutputTemperature = 288.15f; // 26.85
                    ___emitter.outputElements[1].minOutputTemperature = 288.15f;
                    Debug.Log("KNOWBLESSE : electrolyzer modified. ");
                }
                else
                {
                    Debug.Log("KNOWB : But it was not. HaHaHa");
                    Debug.Log("KNOWBLESSE : electrolyzer NOT modified. ");
                }
                    
                


            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
    }
}
