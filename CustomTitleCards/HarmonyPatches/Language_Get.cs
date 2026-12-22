using CustomTitleCards.Settings;
using HarmonyLib;
using TeamCherry.Localization;

namespace CustomTitleCards.HarmonyPatches
{
    [HarmonyPatch(typeof(Language), "Get", [typeof(string), typeof(string)])]
    public static class Language_Get
    {
        [HarmonyPostfix]
        public static void Postfix(ref string key, ref string sheetTitle, ref string __result)
        {
            // We only care about text from the Titles sheet
            if (!sheetTitle.Equals("Titles"))
            {
                return;
            }

            // Get the custom text
            if (ConfigSettings.Presets.ContainsKey(key))
            {
                string overrideValue = ConfigSettings.Presets[key].Value;
                //CustomTitleCards.instance.Log($"{sheetTitle}, {key}: {__result} -> {overrideValue}");
                __result = overrideValue;
            }
        }
    }
}