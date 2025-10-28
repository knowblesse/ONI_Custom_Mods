using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using TUNING;
using UnityEngine;
using Klei;

namespace RescueMyCat
{

    [HarmonyPatch(typeof(Geyser), "OnSpawn")]
    internal class ChangeCoolStemaVent
    {
        private static void Postfix(Geyser __instance, ref ElementEmitter ___emitter)
        {
            Geyser comp1 = __instance.GetComponent<Geyser>();
            
            string name = GeyserConfigurator.FindType(comp1.configuration.typeId).id;
            Debug.Log("KNOWB : Geyser : " + name);
            if(name == "steam")
            {
                Debug.Log("KNOWB : Steam Detected : " + name);
                comp1.configuration.geyserType.element = SimHashes.Water;
                comp1.configuration.geyserType.temperature = 293.15f;
                ___emitter.outputElement = new ElementConverter.OutputElement(50f, SimHashes.Water, 293.15f, outputElementOffsetx: ((float)comp1.outputOffset.x), outputElementOffsety: ((float)comp1.outputOffset.y), addedDiseaseIdx: comp1.configuration.GetDiseaseIdx(), addedDiseaseCount: Mathf.RoundToInt((float)comp1.configuration.GetDiseaseCount() * comp1.configuration.GetEmitRate()));
            }
        }
    }
}
