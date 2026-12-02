using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace LCSoundTool.Patches
{
    [HarmonyPatch(typeof(AudioSource))]
    internal class AudioSourcePatch
    {
        private static readonly Dictionary<string, AudioClip> originalClips = new Dictionary<string, AudioClip>();

        #region HARMONY PATCHES

        [HarmonyPatch(nameof(AudioSource.Play), new Type[] { })]
        [HarmonyPrefix]
        public static void Play_Patch(AudioSource __instance)
        {
            RunDynamicClipReplacement(__instance);
            DebugPlay(__instance, __instance != null ? __instance.clip : null, "is playing", "");
        }
        [HarmonyPatch(nameof(AudioSource.Play), new[] { typeof(ulong) })]
        [HarmonyPrefix]
        public static void Play_UlongPatch(AudioSource __instance)
        {
            RunDynamicClipReplacement(__instance);
            DebugPlay(__instance, __instance != null ? __instance.clip : null, "is playing", "");
        }
        [HarmonyPatch(nameof(AudioSource.Play), new[] { typeof(double) })]
        [HarmonyPrefix]
        public static void Play_DoublePatch(AudioSource __instance)
        {
            RunDynamicClipReplacement(__instance);
            DebugPlay(__instance, __instance != null ? __instance.clip : null, "is playing", "");
        }
        [HarmonyPatch(nameof(AudioSource.PlayDelayed), new[] { typeof(float) })]
        [HarmonyPrefix]
        public static void PlayDelayed_Patch(AudioSource __instance)
        {
            RunDynamicClipReplacement(__instance);
            DebugPlay(__instance, __instance != null ? __instance.clip : null, "is playing", " with delay");
        }
        [HarmonyPatch(nameof(AudioSource.PlayClipAtPoint), new[] { typeof(AudioClip), typeof(Vector3), typeof(float) })]
        [HarmonyPrefix]
        public static bool PlayClipAtPoint_Patch(AudioClip clip, Vector3 position, float volume)
        {
            // v81 fork: without a clip, let the game's own method handle (and report) it instead of throwing here.
            if (clip == null)
                return true;

            // You can use this naming convention to identify these ClipAtPoint sounds for your replacements.
            GameObject gameObject = new GameObject($"ClipAtPoint_{clip}");
            gameObject.transform.position = position;
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = clip;
            audioSource.spatialBlend = 1f;
            audioSource.volume = volume;

            // Play() is patched too, so the replacement happens there.
            audioSource.Play();

            DebugPlay(audioSource, audioSource.clip, "is playing", $" at point {position}");

            // Use the clip that actually plays (it may have been replaced) for the lifetime.
            AudioClip playing = audioSource.clip != null ? audioSource.clip : clip;
            UnityEngine.Object.Destroy(gameObject, playing.length * ((Time.timeScale < 0.01f) ? 0.01f : Time.timeScale));

            return false;
        }
        [HarmonyPatch(nameof(AudioSource.PlayOneShotHelper), new[] { typeof(AudioSource), typeof(AudioClip), typeof(float) })]
        [HarmonyPrefix]
        public static void PlayOneShotHelper_Patch(AudioSource source, ref AudioClip clip, float volumeScale)
        {
            clip = ReplaceClipWithNew(clip, source);

            DebugPlay(source, clip, "is playing one shot", "");
        }
        #endregion

        #region DEBUG METHODS
        private static string ClipName(AudioClip clip) => clip != null ? clip.name : "(no clip)";

        // One debug method for all play kinds (was four copies). Logs nothing unless F5 debugging is on.
        private static void DebugPlay(AudioSource source, AudioClip clip, string verb, string suffix)
        {
            if (source == null || !(SoundTool.debugAudioSources || SoundTool.indepthDebugging))
                return;

            if (!SoundTool.indepthDebugging)
            {
                SoundTool.Instance.logger.LogDebug($"{source} at {source.transform.root} {verb} {ClipName(clip)}{suffix}");
                return;
            }

            SoundTool.Instance.logger.LogDebug($"{source} {verb} {ClipName(clip)}{suffix} at");
            for (Transform t = source.transform.parent; t != null; t = t.parent)
                SoundTool.Instance.logger.LogDebug($"--- {t}");
        }
        #endregion

        #region DYNAMIC CLIP REPLACEMENT METHODS
        /// <summary>The replacement key for this clip: "clip#source" when a source-specific replacement matches this
        /// AudioSource's GameObject name, else the clip's own name. Same matching as the original (substring, ordinal),
        /// but without copying and splitting every key on every sound played.</summary>
        private static string FindFinalName(string clipName, string sourceName)
        {
            string finalName = clipName;
            if (sourceName == null || SoundTool.replacedClips.Count == 0)
                return finalName;

            foreach (string key in SoundTool.replacedClips.Keys)
            {
                int hash = key.IndexOf('#');
                if (hash < 0 || key.IndexOf('#', hash + 1) >= 0)
                    continue;   // only keys with exactly one '#'
                if (key.IndexOf(clipName, 0, hash, StringComparison.Ordinal) >= 0
                    && key.IndexOf(sourceName, hash + 1, StringComparison.Ordinal) >= 0)
                {
                    finalName = clipName + "#" + key.Substring(hash + 1);
                }
            }
            return finalName;
        }

        /// <summary>Whether a source-restricted replacement applies to this GameObject name.</summary>
        private static bool SourceAllows(ReplacementAudioClip replacement, string sourceName)
        {
            if (string.IsNullOrEmpty(replacement.source))
                return true;
            if (sourceName == null)
                return false;
            foreach (string s in replacement.source.Split(','))
            {
                if (s == sourceName)
                    return true;
            }
            return false;
        }

        /// <summary>Picks one of the replacement clips by chance, as the original did. Null if none was picked.</summary>
        private static RandomAudioClip PickRandom(ReplacementAudioClip replacement)
        {
            List<RandomAudioClip> clips = replacement.clips;
            float totalChance = 0f;
            for (int i = 0; i < clips.Count; i++)
                totalChance += clips[i].chance;

            float randomValue = UnityEngine.Random.Range(0f, totalChance);
            for (int i = 0; i < clips.Count; i++)
            {
                if (randomValue <= clips[i].chance)
                    return clips[i];
                randomValue -= clips[i].chance;
            }
            return null;
        }

        private static void RunDynamicClipReplacement(AudioSource instance)
        {
            if (instance == null || instance.clip == null)
                return;

            string sourceName = instance.gameObject.name;
            string clipName = instance.clip.GetName();
            string finalName = FindFinalName(clipName, sourceName);

            if (SoundTool.infoDebugging)
                SoundTool.Instance.logger.LogDebug($"sourceName {sourceName} clipName {clipName} finalName {finalName}");

            if (SoundTool.replacedClips.TryGetValue(finalName, out ReplacementAudioClip replacement))
            {
                if (!replacement.canPlay)
                    return;

                if (!originalClips.ContainsKey(sourceName))
                    originalClips.Add(sourceName, instance.clip);

                bool replaceClip = SourceAllows(replacement, sourceName);
                RandomAudioClip picked = PickRandom(replacement);
                if (picked == null)
                    return;

                if (replaceClip)
                {
                    if (SoundTool.infoDebugging)
                        SoundTool.Instance.logger.LogDebug($"clip replaced with {picked.clip}");
                    instance.clip = picked.clip;
                }
                else if (originalClips.TryGetValue(sourceName, out AudioClip original))
                {
                    // Not allowed for this source: put the vanilla clip back.
                    instance.clip = original;
                    originalClips.Remove(sourceName);
                    if (SoundTool.infoDebugging)
                        SoundTool.Instance.logger.LogDebug($"clip restored to {original}");
                }
            }
            // No replacement (any more): if we swapped this source's clip before, restore the original once.
            else if (originalClips.TryGetValue(sourceName, out AudioClip original))
            {
                instance.clip = original;
                originalClips.Remove(sourceName);
                if (SoundTool.infoDebugging)
                    SoundTool.Instance.logger.LogDebug($"clip restored to {original}");   // v81 fork: was read after Remove, which threw
            }
        }

        private static AudioClip ReplaceClipWithNew(AudioClip original, AudioSource source = null)
        {
            if (original == null)
                return original;

            string clipName = original.GetName();
            string sourceName = source != null ? source.gameObject.name : null;   // v81 fork: was read before the null check
            string finalName = FindFinalName(clipName, sourceName);

            if (SoundTool.infoDebugging)
                SoundTool.Instance.logger.LogDebug($"one shot: sourceName {sourceName ?? "(none)"} clipName {clipName} finalName {finalName}");

            if (SoundTool.replacedClips.TryGetValue(finalName, out ReplacementAudioClip replacement))
            {
                if (!replacement.canPlay)
                    return original;

                if (!originalClips.ContainsKey(finalName))
                    originalClips.Add(finalName, original);

                bool replaceClip = SourceAllows(replacement, sourceName);
                RandomAudioClip picked = PickRandom(replacement);
                if (picked == null)
                    return original;

                if (replaceClip)
                {
                    if (SoundTool.infoDebugging)
                        SoundTool.Instance.logger.LogDebug($"clip replaced with {picked.clip}");
                    return picked.clip;
                }
                if (originalClips.TryGetValue(finalName, out AudioClip kept))
                {
                    originalClips.Remove(finalName);
                    return kept;
                }
                return original;
            }
            if (originalClips.TryGetValue(finalName, out AudioClip saved))
            {
                originalClips.Remove(finalName);
                if (SoundTool.infoDebugging)
                    SoundTool.Instance.logger.LogDebug($"clip restored to {saved}");   // v81 fork: was read after Remove, which threw
                return saved;
            }

            return original;
        }
        #endregion
    }
}
