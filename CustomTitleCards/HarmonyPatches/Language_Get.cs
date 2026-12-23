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
            //CustomTitleCards.instance.Log($"Getting text for {sheetTitle}, {key}: {__result}");

            if (CheckForKey(sheetTitle, key))
            {
                // Get the custom text
                if (ConfigSettings.Presets.ContainsKey(key))
                {
                    string overrideValue = ConfigSettings.Presets[key].Value;
                    //CustomTitleCards.instance.Log($"{sheetTitle}, {key}: {__result} -> {overrideValue}");
                    __result = overrideValue;
                }
            }
        }

        /// <summary>
        /// Determines if the given string might have an override
        /// </summary>
        /// <param name="sheetTitle"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static bool CheckForKey(string sheetTitle, string key)
        {
            // Most title cards are found in the Titles sheet
            if (sheetTitle.Equals("Titles"))
            {
                return true;
            }

            // Act Titles are found in General
            if (sheetTitle.Equals("General") && 
                key.StartsWith("ACT_"))
            {
                return true;
            }

            return false;
        }
    }
}