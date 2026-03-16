using BepInEx;
using CustomTitleCards.Settings;
using HarmonyLib;

namespace CustomTitleCards;

[BepInAutoPlugin(id: "io.github.danielstegink.customtitlecards")]
public partial class CustomTitleCards : BaseUnityPlugin
{
    internal static CustomTitleCards instance;

    private void Awake()
    {
        // Put your initialization logic here
        instance = this;

        Log($"Plugin {Name} ({Id}) has loaded!");
    }

    private void Start()
    {
        ConfigSettings.Initialize(Config);

        Harmony harmony = new Harmony(Id);
        harmony.PatchAll();
    }

    /// <summary>
    /// Shared logger for external classes
    /// </summary>
    /// <param name="message"></param>
    internal void Log(string message)
    {
        Logger.LogInfo(message);
    }
}