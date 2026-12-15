using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace TNRD.Zeepkist.GTR.Patching.Patches;

internal static class RecordingTimingControls
{
    public static event Action Used;

    [HarmonyPatch]
    private static class PauseMenu
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(PauseMenuUI), nameof(PauseMenuUI.OnOpen));
            yield return AccessTools.Method(typeof(AdventurePauseUI), nameof(AdventurePauseUI.OnOpen));
        }

        private static void Prefix() => Used?.Invoke();
    }

    [HarmonyPatch]
    private static class TimeControls
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(FlyingCameraScript), "HandleInputs");
            yield return AccessTools.Method(typeof(FlyingCameraScriptDetached), "Update");
            yield return AccessTools.Method(typeof(PlayerManager), "Update");
            yield return AccessTools.Method(typeof(PauzeTime), "Update");
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo setter = AccessTools.PropertySetter(typeof(Time), nameof(Time.timeScale));
            MethodInfo observe = AccessTools.Method(typeof(TimeControls), nameof(SetTimeScale));
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.Calls(setter))
                    instruction.operand = observe;

                yield return instruction;
            }
        }

        private static void SetTimeScale(float timeScale)
        {
            Used?.Invoke();
            Time.timeScale = timeScale;
        }
    }
}
