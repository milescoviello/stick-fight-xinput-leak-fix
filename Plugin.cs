using BepInEx;
using HarmonyLib;

namespace StickFightXInputLeakFix
{
    // Fixes a memory leak in Stick Fight: The Game. See README.md.
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "stickfight.xinput-leak-fix";
        public const string Name = "Stick Fight XInput Leak Fix";
        public const string Version = "1.0.0";

        private void Awake()
        {
            Logger.LogInfo(XInputLeakFix.Install(new Harmony(Guid)));
        }
    }
}
