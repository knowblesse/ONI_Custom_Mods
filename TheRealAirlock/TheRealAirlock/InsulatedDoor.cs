using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TUNING;
using UnityEngine;

namespace Insulated
{
    [HarmonyPatch(typeof(Db))]
    [HarmonyPatch("Initialize")]
    public static class Db_Initialize_Patch
    {
        public static void Prefix()
        {
        }

        public static void Postfix()
        {
            doorHelpers.doorBuildMenu("InsulatedManualPressureDoor", "Base", "ManualPressureDoor");
            doorHelpers.doorBuildMenu("InsulatedPressureDoor", "Base", "PressureDoor");
            doorHelpers.doorBuildMenu("TinyInsulatedManualPressureDoor", "Base", "InsulatedManualPressureDoor");
            doorHelpers.doorBuildMenu("TinyInsulatedPressureDoor", "Base", "InsulatedPressureDoor");
            doorHelpers.doorTechTree("InsulatedManualPressureDoor", "TemperatureModulation");
            doorHelpers.doorTechTree("InsulatedPressureDoor", "HVAC");
            doorHelpers.doorTechTree("TinyInsulatedManualPressureDoor", "TemperatureModulation");
            doorHelpers.doorTechTree("TinyInsulatedPressureDoor", "HVAC");
        }
    }

    public class doorHelpers
    {
        public static void doorBuildMenu(string door, string menu, string pred)
        {
            int index = ((List<PlanScreen.PlanInfo>)BUILDINGS.PLANORDER).FindIndex((Predicate<PlanScreen.PlanInfo>)(x => HashedString.op_Equality((HashedString)x.category, HashedString.op_Implicit(menu))));
            if (index < 0)
                return;
            IList<string> data = (IList<string>)((List<PlanScreen.PlanInfo>)BUILDINGS.PLANORDER)[index].data;
            int num = -1;
            foreach (string str in (IEnumerable<string>)data)
            {
                if (str.Equals(pred))
                    num = data.IndexOf(str);
            }
            if (num == -1)
                return;
            data.Insert(num + 1, door);
        }

        public static void doorTechTree(string door, string group)
        {
            if (group == "none")
                return;
            ((List<string>)((ResourceSet<Tech>)Db.Get().Techs).TryGet(group)?.unlockedItemIDs).Add(door);
        }
    }
}
