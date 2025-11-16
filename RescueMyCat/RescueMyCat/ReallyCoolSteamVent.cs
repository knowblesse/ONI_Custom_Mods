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
        private static void Postfix(Geyser __instance)
        {
            Debug.Log("KNOWB : 1");
            Geyser geyser = __instance.GetComponent<Geyser>();
            Debug.Log("KNOWB : 2");
            string name = GeyserConfigurator.FindType(geyser.configuration.typeId).id;
            Debug.Log("KNOWB : Geyser : " + name);
            if(name == "steam")
            {
                Debug.Log("KNOWB : Steam Detected : " + name);
                // 1. Change geyser setting : no effect to function, but changes description
                geyser.configuration.geyserType.element = SimHashes.Water;  // change steam to water
                geyser.configuration.geyserType.temperature = 293.15f; // 20 Celcius

                // 2. Change geyser's actual output function
                var emitter = __instance.GetComponent<ElementEmitter>();
                if (emitter == null)
                {
                    Debug.Log("KNOWB : Can not find ElementEmitter");
                    return;
                }
                emitter.outputElement = new ElementConverter.OutputElement(
                    geyser.configuration.GetEmitRate(),//EmitRate 
                    geyser.configuration.geyserType.element,//Element
                    geyser.configuration.geyserType.temperature,// Temp
                    false, //useEntityTemperature
                    false, //storeOutput
                    outputElementOffsetx: ((float)geyser.outputOffset.x), outputElementOffsety: ((float)geyser.outputOffset.y),
                    addedDiseaseIdx: geyser.configuration.GetDiseaseIdx(),
                    addedDiseaseCount: Mathf.RoundToInt((float)geyser.configuration.GetDiseaseCount() * geyser.configuration.GetEmitRate()));
            }
        }
    }
}
