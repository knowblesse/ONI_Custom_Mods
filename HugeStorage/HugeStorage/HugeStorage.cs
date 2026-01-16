using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

using HarmonyLib;

namespace HugeStorage
{

    public class HugeStorage
    {
        [HarmonyPatch(typeof(Battery), "OnSpawn")]
        private static class Battery_OnSpawn_Patch
        {
            private static void Postfix(Battery __instance)
            {
                Building component = __instance.GetComponent<Building>();
                if (!(bool)(UnityEngine.Object)component)
                    return;
                string prefabId = component.Def.PrefabID;
                try
                {
                    if (prefabId == "PowerTransformer" || prefabId == "PowerTransformerSmall")
                        return;
                    __instance.capacity *= 2;
                    Debug.Log("HUGE :  Battery Capacity changed x2");
                }
                catch (Exception ex)
                {
                    Debug.Log((object)("HUGE : " + prefabId + " - " + ex.Message));
                    Debug.LogException(ex);
                }
            }
        }


        [HarmonyPatch(typeof(LimitValve), "OnSpawn")]
        private static class LimitValue_OnSpawn_Patch
        {
            private static void Postfix(LimitValve __instance)
            {
                __instance.maxLimitKg = 10000f;
            }
        }

        [HarmonyPatch(typeof(LimitValveTuning), "GetDefaultSlider")]
        private static class LimitValveTuning_Patch
        {
            private static void Postfix(ref NonLinearSlider.Range[] __result)
            {
                __result =  new NonLinearSlider.Range[3]
                {
                    new NonLinearSlider.Range(40f, 100f),
                    new NonLinearSlider.Range(30f, 2000f),
                    new NonLinearSlider.Range(30f, 10000f)
                };
            }
        }

        [HarmonyPatch(typeof(HighEnergyParticleStorage), "OnSpawn")]
        private static class HighEnergyParticleStorage_OnSpawn_Patch
        {
            private static void Postfix(HighEnergyParticleStorage __instance)
            {
                Building component1 = __instance.GetComponent<Building>();
                string prefabID = component1.Def.PrefabID;
                if (prefabID == "HEPEngine")
                {
                    __instance.capacity *= 2;
                }
            }
        }


        [HarmonyPatch(typeof(Storage), "OnSpawn")]
        private static class Storage_OnSpawn_Patch
        {
            private static void Postfix(Storage __instance)
            {

                Building component1 = __instance.GetComponent<Building>();

                if (!(bool)(UnityEngine.Object)component1)
                    return;
                string prefabId = component1.Def.PrefabID;
                Debug.Log("HUGE : Storage Detected : " + prefabId);
                try
                {
                    switch (prefabId)
                    {
                        case "GasReservoir":
                        case "LiquidReservoir":
                        case "ObjectDispenser":
                        case "StorageLocker":
                        case "StorageLockerSmart":
                        case "RationBox":
                        case "Refrigerator":
                            __instance.capacityKg *= 4;
                            Debug.Log("HUGE : Building changed x4");
                            break;
                        case "KeroseneEngineClusterSmall":
                        case "LiquidFuelTankCluster":
                        case "OxidizerTankLiquidCluster":
                            __instance.capacityKg *= 2;
                            Debug.Log("HUGE : Building changed x2");
                            break;
                    }
                    
                    IUserControlledCapacity component2 = __instance.GetComponent<IUserControlledCapacity>();
                    if (component2 != null)
                    {
                        if (prefabId != "Refrigerator")
                        {
                            component2.UserMaxCapacity = Mathf.Min(__instance.capacityKg, component2.UserMaxCapacity);
                        }
                    }

                    ConduitConsumer component3 = __instance.GetComponent<ConduitConsumer>();
                    if (component3 != null)
                    {
                        switch (prefabId)
                        {
                            case "GasReservoir":
                            case "LiquidReservoir":
                            case "ObjectDispenser":
                            case "StorageLocker":
                            case "StorageLockerSmart":
                            case "RationBox":
                            case "Refrigerator":
                                component3.capacityKG *= 4;
                                Debug.Log("HUGE : ConduitConsumner changed x4");
                                break;
                            case "KeroseneEngineClusterSmall":
                            case "LiquidFuelTankCluster":
                            case "OxidizerTankLiquidCluster":
                                component3.capacityKG *= 2;
                                Debug.Log("HUGE : ConduitConsummer changed x2");
                                break;
                            case "CO2EngineConfig":
                                component3.capacityKG *= 2;
                                break;
                        }
                    }

                    if (prefabId == "KeroseneEngineClusterSmall")
                    {
                        Debug.Log("HUGE : Engine modified");
                        FuelTank fuelTank = __instance.GetComponent<FuelTank>();
                        if (fuelTank != null)
                        {
                            fuelTank.targetFillMass = 900f;
                            fuelTank.physicalFuelCapacity = 900f;
                            Debug.Log("HUGE : Engine modified");
                        }
                    }

                    if (prefabId == "LiquidFuelTankCluster")
                    {
                        Debug.Log("HUGE : Tank modified");
                        FuelTank fuelTank = __instance.GetComponent<FuelTank>();
                        if (fuelTank != null)
                        {
                            fuelTank.targetFillMass = 1800f;
                            fuelTank.physicalFuelCapacity = 1800f;
                            Debug.Log("HUGE : Engine modified");
                        }
                    }
                    
                    if (prefabId == "OxidizerTankLiquidCluster")
                    {
                        Debug.Log("HUGE : Liquid Oxidizer Tank modified");
                        OxidizerTank oxidizerTank = __instance.GetComponent<OxidizerTank>();
                        if (oxidizerTank != null)
                        {
                            oxidizerTank.targetFillMass = 900f;
                            oxidizerTank.maxFillMass = 900f;
                            Debug.Log("HUGE : Engine modified");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.Log((object)("HUGE : " + prefabId + " - " + ex.Message));
                    Debug.LogException(ex);
                }
            }
        }


        //[HarmonyPatch(typeof(Refrigerator), "OnSpawn")]
        //private static class Refrigerator_OnSpawn_Patch
        //{
        //    private static void Postfix(Refrigerator __instance)
        //    {
        //        //__instance.UserMaxCapacity *= 4;
        //    }
        //}

    }
}
