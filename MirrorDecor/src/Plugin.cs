// MirrorDecor v81 Patch: our own code, GPL-3.0 (see LICENSE-GPL-3.0). MirrorDecor itself is quackandcheese's and is not included.
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace MirrorDecorV81Patch
{
    /// <summary>
    /// Loads after MirrorDecor (hard dependency) and replaces its static <c>MirrorDecor.Plugin.Resize(RenderTexture, int, int)</c>
    /// with <see cref="ResizeFix.Prefix"/>, which never releases the mirror's render texture while a camera still draws into it.
    /// </summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(MirrorDecorGuid, BepInDependency.DependencyFlags.HardDependency)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.mirrordecor_v81_patch";
        public const string Name = "MirrorDecor v81 Patch";
        public const string Version = "81.0.0";

        /// <summary>The original mod's BepInEx plugin GUID (quackandcheese/MirrorDecor 1.3.3).</summary>
        public const string MirrorDecorGuid = "quackandcheese.mirrordecor";

        private const string ResizeMethod = "MirrorDecor.Plugin:Resize";

        private void Awake()
        {
            var resize = AccessTools.Method(ResizeMethod, new[] { typeof(RenderTexture), typeof(int), typeof(int) });
            if (resize == null)
            {
                // A future MirrorDecor without this method: nothing to fix, and nothing is patched.
                Logger.LogError($"{ResizeMethod}(RenderTexture, int, int) was not found in this MirrorDecor version, so nothing was patched.");
                return;
            }

            new Harmony(Guid).Patch(resize, prefix: new HarmonyMethod(typeof(ResizeFix), nameof(ResizeFix.Prefix)));
            Logger.LogInfo($"Patched {ResizeMethod}: the mirror's render texture is no longer released while a camera uses it.");
        }
    }
}
