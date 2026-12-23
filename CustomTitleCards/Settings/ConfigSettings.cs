using BepInEx.Configuration;
using System.Collections.Generic;
using System.Linq;
using TeamCherry.Localization;

namespace CustomTitleCards.Settings
{
    public static class ConfigSettings
    {
        /// <summary>
        /// Stores presets for ease of reference
        /// </summary>
        public static Dictionary<string, ConfigEntry<string>> Presets = new Dictionary<string, ConfigEntry<string>>();

        /// <summary>
        /// Initializes the settings
        /// </summary>
        /// <param name="config"></param>
        public static void Initialize(ConfigFile config)
        {
            // First, build a list of all default values
            Dictionary<string, string> defaults = new Dictionary<string, string>();
            foreach (string key in Language.GetKeys("Titles"))
            {
                defaults.Add(key, Language.Get(key, "Titles"));
            }

            foreach (string key in Language.GetKeys("General"))
            {
                if (key.StartsWith("ACT_"))
                {
                    defaults.Add(key, Language.Get(key, "General"));
                }
            }

            // Next, combine defaults so you have a complete string, a shared prefix, and a list of related keys
            Dictionary<string, ConfigSection> sections = new Dictionary<string, ConfigSection>();
            foreach (string key in defaults.Keys)
            {
                string prefix = key.Replace("_MAIN", "")
                                    .Replace("_SUPER", "")
                                    .Replace("_SUB", "")
                                    .Replace("_NAME", "");
                if (!sections.Keys.Contains(prefix))
                {
                    sections.Add(prefix, new ConfigSection());
                }

                ConfigSection section = sections[prefix];
                int index = -1;
                if (key.EndsWith("_SUPER"))
                {
                    index = 0;
                }
                else if (key.EndsWith("_MAIN"))
                {
                    index = 1;
                }
                else if (key.EndsWith("_SUB"))
                {
                    index = 2;
                }
                else if (key.StartsWith("ACT_") && 
                            key.EndsWith("_NAME"))
                {
                    index = 1;
                }
                else if (key.Equals("GAME_TITLE"))
                {
                    index = 0;
                }

                if (index >= 0)
                {
                    section.Keys[index] = key;
                    section.Texts[index] = defaults[key];
                }
            }

            // Finally, build out the config settings using new section structures
            foreach (string prefix in sections.Keys)
            {
                ConfigSection section = sections[prefix];
                string sectionName = section.CompleteString();
                int length = sections[prefix].Keys.Length;
                for (int i = 0; i < length; i++)
                {
                    string key = sections[prefix].Keys[i];
                    if (string.IsNullOrWhiteSpace(key))
                    {
                        continue;
                    }

                    string userFriendlyKey = $"{prefix}_{i + 1}";
                    string defaultValue = section.Texts[i];
                    Presets.Add(key, config.Bind(sectionName, userFriendlyKey, defaultValue, ""));
                }
            }
        }
    }
}