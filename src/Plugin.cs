using BepInEx;
using HarmonyLib;

namespace Valerius
{
    [BepInPlugin(ModIdentity.Guid, ModIdentity.Name, ModIdentity.Version)]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
#if DEBUG
            Logger.LogInfo($"DEBUG BUILD {ModIdentity.BuildFingerprint}");
#endif
            new Harmony(ModIdentity.Guid).PatchAll();
        }
    }
}
