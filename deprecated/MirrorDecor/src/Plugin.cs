// MirrorDecor v81 Patch: our own code, GPL-3.0 (see LICENSE-GPL-3.0). MirrorDecor itself is quackandcheese's and is not included.
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace MirrorDecorV81Patch
{
    /// <summary>
    /// Loads after MirrorDecor (hard dependency). Takes the mirror render texture off the mirror prefab's camera (only live mirrors
    /// hold it, see <see cref="MirrorCameraTarget"/>) and replaces the static <c>MirrorDecor.Plugin.Resize(RenderTexture, int, int)</c>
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
        private const string MirrorDecorPlugin = "MirrorDecor.Plugin";
        private const string BundleField = MirrorDecorPlugin + ".Bundle";
        private const string MirrorTexturePath = "Assets/Mirror/Materials/Mirror.renderTexture";

        private void Awake()
        {
            DetachPrefabCameras();
            PatchResize();
        }

        /// <summary>
        /// MirrorDecor's mirror prefab (in its asset bundle) has a Camera whose targetTexture is the mirror's render texture,
        /// so the texture stays "set as Camera.targetTexture" even when no mirror exists. Clear it on the prefab and let
        /// <see cref="MirrorCameraTarget"/> give it only to live mirrors. MirrorDecor's Awake has already loaded the bundle
        /// and registered the mirror (BepInEx loads the dependency first).
        /// </summary>
        private void DetachPrefabCameras()
        {
            var bundleField = AccessTools.Field(AccessTools.TypeByName(MirrorDecorPlugin), "Bundle");
            var bundle = bundleField?.GetValue(null) as AssetBundle;
            if (bundle == null)
            {
                Logger.LogError($"{BundleField} was not found or is not loaded, so the mirror prefab was not changed.");
                return;
            }

            var texture = bundle.LoadAsset<RenderTexture>(MirrorTexturePath);
            if (texture == null)
            {
                Logger.LogError($"{MirrorTexturePath} was not found in MirrorDecor's bundle, so the mirror prefab was not changed.");
                return;
            }
            MirrorCameraTarget.MirrorTexture = texture;

            var detached = 0;
            foreach (var prefab in bundle.LoadAllAssets<GameObject>())
            {
                foreach (var camera in prefab.GetComponentsInChildren<Camera>(true))
                {
                    if (camera.targetTexture != texture)
                        continue;
                    camera.targetTexture = null;
                    if (camera.GetComponent<MirrorCameraTarget>() == null)
                        camera.gameObject.AddComponent<MirrorCameraTarget>();
                    detached++;
                }
            }

            if (detached == 0)
                Logger.LogWarning("No camera in MirrorDecor's prefabs uses the mirror texture; the mirror prefab was not changed.");
            else
                Logger.LogInfo($"Mirror prefab: {detached} camera(s) now take the mirror texture only while a mirror is in the ship.");
        }

        private void PatchResize()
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
