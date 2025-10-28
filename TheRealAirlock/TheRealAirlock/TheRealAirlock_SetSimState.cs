using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using System.Reflection;

namespace TheRealAirlock
{
    [HarmonyPatch(typeof(Door), "SetSimState")]
    internal class TheRealAirlock_SetSimState : KMod.UserMod2
    {
        private static bool Prefix(Door __instance, bool is_door_open, IList<int> cells)
        {
            if ((UnityEngine.Object)__instance.gameObject == (UnityEngine.Object)null)
                return true;
            Door.ControlState controlState = Traverse.Create((object)__instance).Field("controlState").GetValue<Door.ControlState>();
            if (__instance.doorType == Door.DoorType.Internal || controlState == Door.ControlState.Opened)
                return true;
            PrimaryElement component = __instance.GetComponent<PrimaryElement>();
            float mass = component.Mass / (float)cells.Count;
            for (int index = 0; index < cells.Count; ++index)
            {
                int cell = cells[index];
                World.Instance.groundRenderer.MarkDirty(cell);
                /******************************************************************/
                SimMessages.SetCellProperties(cell, (byte)4);
                if (is_door_open)
                {
                    MethodInfo method = AccessTools.Method(typeof(Door), "OnSimDoorOpened");
                    HandleVector<Game.CallbackInfo>.Handle handle = Game.Instance.callbackManager.Add(new Game.CallbackInfo((System.Action)Delegate.CreateDelegate(typeof(System.Action), (object)__instance, method)));
                    //SimMessages.Dig(cell, handle.index, true);
                    //if (__instance.ShouldBlockFallingSand)
                    //{
                    //    SimMessages.ClearCellProperties(cell, (byte)4);
                    //    break;
                    //}
                    SimMessages.ReplaceAndDisplaceElement(cell, component.ElementID, CellEventLogger.Instance.DoorOpen, mass, component.Temperature, callbackIdx: handle.index);
                }
                else
                {
                    MethodInfo method = AccessTools.Method(typeof(Door), "OnSimDoorClosed");
                    HandleVector<Game.CallbackInfo>.Handle handle1 = Game.Instance.callbackManager.Add(new Game.CallbackInfo((System.Action)Delegate.CreateDelegate(typeof(System.Action), (object)__instance, method)));
                    float temperature = component.Temperature;
                    if ((double)temperature <= 0.0)
                        temperature = component.Temperature;
                    SimMessages.ReplaceAndDisplaceElement(cell, component.ElementID, CellEventLogger.Instance.DoorClose, mass, temperature, callbackIdx: handle1.index);
                }
                /******************************************************************/
            }
            return false;
        }
    }
}
