using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using CustomSounds.Patches;
using HarmonyLib;
using LCSoundTool;
using UnityEngine;

namespace CustomSounds;

// CustomSounds by Clementinise (GPL-3.0), 2.3.2, recovered from the released DLL and cleaned up for the v81 fork.
// Same plugin GUID ("CustomSounds") with a higher version, so BepInEx loads this and skips the original if both are installed.
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    /// <summary>One sound file found in a CustomSounds folder.</summary>
    public struct SoundData
    {
        public string SoundName;          // the game sound it replaces (file name before the first '-')
        public float? RandomPercentage;   // from a trailing "-NN" in the file name: NN% chance
        public string CustomName;         // the words between the sound name and the percentage
        public string FilePath;
        public string FileExtension;      // "wav", "ogg" or "mp3"
        public string PackName;           // the folder it's in
        public string AudioSource;        // from a parent folder named "<GameObject>-AS": only replace on that AudioSource
        public string DirectoryPath;
        public string RelativeDirectoryPath;   // below the CustomSounds folder, for the terminal listing
    }

    /// <summary>The loaded sounds as folders, for the terminal "list" and "reload" output.</summary>
    public class FolderTree
    {
        public Dictionary<string, FolderTree> SubFolders { get; set; } = new Dictionary<string, FolderTree>();
        public List<SoundData> Files { get; set; } = new List<SoundData>();
    }

    public static class SoundDataProcessor
    {
        public static FolderTree BuildFolderTree(List<SoundData> soundDataList)
        {
            FolderTree root = new FolderTree();
            foreach (SoundData soundData in soundDataList)
            {
                FolderTree node = root;
                // v81 fork: the decompiled 2.3.2 passed '\u0001' here as a second separator character; the original
                // meant StringSplitOptions.RemoveEmptyEntries (value 1), so empty names are skipped again.
                foreach (string folder in (soundData.RelativeDirectoryPath ?? "").Split(new[] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!node.SubFolders.TryGetValue(folder, out FolderTree child))
                    {
                        child = new FolderTree();
                        node.SubFolders[folder] = child;
                    }
                    node = child;
                }
                node.Files.Add(soundData);
            }
            return root;
        }

        public static string DisplayTree(bool isListing, FolderTree tree, int indent = 0, bool isRoot = true, int soundCount = 0)
        {
            StringBuilder sb = new StringBuilder();
            if (isRoot)
            {
                soundCount = CountSounds(tree);
                string header = isListing ? "Listing all currently loaded custom sounds:" : "Customsounds reloaded.";
                sb.AppendLine(header + $" ({soundCount} sounds)");
            }
            foreach (KeyValuePair<string, FolderTree> subFolder in tree.SubFolders)
            {
                if (isRoot)
                    sb.Append('\n');
                string folderName = subFolder.Key.EndsWith("-AS", StringComparison.Ordinal)
                    ? subFolder.Key.Substring(0, subFolder.Key.Length - 3) + " (AudioSource)"
                    : subFolder.Key;
                sb.AppendLine(new string(' ', indent * 2) + (indent > 0 ? "∟ " : "") + folderName + " :");
                sb.Append(DisplayTree(isListing, subFolder.Value, indent + 1, isRoot: false));
            }
            foreach (SoundData file in tree.Files)
            {
                string random = file.RandomPercentage.HasValue ? $" (Random: {file.RandomPercentage * 100f}%)" : "";
                string custom = string.IsNullOrEmpty(file.CustomName) ? "" : " [" + file.CustomName + "]";
                sb.AppendLine(new string(' ', indent * 2) + "- " + file.SoundName + random + custom + " [" + file.FileExtension.ToUpperInvariant() + "]");
            }
            return sb.ToString();
        }

        private static int CountSounds(FolderTree tree)
        {
            int count = tree.Files.Count;
            foreach (FolderTree sub in tree.SubFolders.Values)
                count += CountSounds(sub);
            return count;
        }
    }

    private const string PLUGIN_GUID = "CustomSounds";
    private const string PLUGIN_NAME = "Custom Sounds v81 Fork";
    private const string PLUGIN_VERSION = "81.1.0";

    public static Plugin Instance;

    internal ManualLogSource logger;

    private Harmony harmony;

    public HashSet<string> currentSounds = new HashSet<string>();
    public HashSet<string> oldSounds = new HashSet<string>();
    public HashSet<string> modifiedSounds = new HashSet<string>();
    public Dictionary<string, string> soundHashes = new Dictionary<string, string>();
    public Dictionary<string, string> soundPacks = new Dictionary<string, string>();

    public static bool hasAcceptedSync = false;

    public static List<SoundData> soundDataList = new List<SoundData>();

    public static bool Initialized { get; private set; }

    private void Awake()
    {
        if (Instance != null)
            return;

        Instance = this;
        logger = BepInEx.Logging.Logger.CreateLogSource(PLUGIN_GUID);
        harmony = new Harmony(PLUGIN_GUID);
        harmony.PatchAll(typeof(TerminalParsePlayerSentencePatch));
        modifiedSounds = new HashSet<string>();

        string customSoundsFolder = GetCustomSoundsFolderPath();
        if (!Directory.Exists(customSoundsFolder))
        {
            logger.LogInfo("\"CustomSounds\" folder not found. Creating it now.");
            Directory.CreateDirectory(Path.Combine(customSoundsFolder, "YourOwnSoundPack"));
            File.WriteAllText(Path.Combine(customSoundsFolder, "READ-ME-PLEASE.txt"),
                "If you're interested in creating your own sound pack, please refer to the 'For Sound Packs Creator' section on the CustomSounds Thunderstore page. If you simply wish to replace a few sounds on your own, you can drop the desired sounds into the 'YourOwnSoundPack' folder.");
        }

        // CustomSounds needs BepInEx's manager object kept alive. If BepInEx.cfg has HideManagerGameObject = false,
        // it's set to true (as the original did) and the main menu asks for a restart.
        string bepInExConfig = Paths.BepInExConfigPath;
        try
        {
            List<string> lines = File.ReadAllLines(bepInExConfig).ToList();
            int index = lines.FindIndex(line => line.StartsWith("HideManagerGameObject", StringComparison.Ordinal));
            if (index != -1 && lines[index].Contains("false"))
            {
                logger.LogInfo("\"HideManagerGameObject\" value not correctly set. Fixing it now.");
                lines[index] = "HideManagerGameObject = true";
                File.WriteAllLines(bepInExConfig, lines);
                harmony.PatchAll(typeof(MenuPatcher));
            }
            else if (index != -1)
            {
                logger.LogDebug("\"HideManagerGameObject\" is correctly set to true.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError("Error modifying config file: " + ex.Message);
        }

        // Netcode: run the network setup NetcodePatcher generated.
        foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic))
            {
                if (method.GetCustomAttributes(typeof(RuntimeInitializeOnLoadMethodAttribute), inherit: false).Length != 0)
                    method.Invoke(null, null);
            }
        }
        logger.LogInfo("Plugin CustomSounds is loaded!");
    }

    // The original loads sounds from Start, or from OnDestroy when BepInEx's manager object is destroyed before Start runs.
    internal void Start() => Initialize();

    internal void OnDestroy() => Initialize();

    internal void Initialize()
    {
        if (Initialized)
            return;
        Initialized = true;
        ReloadSounds();
    }

    public GameObject LoadNetworkPrefabFromEmbeddedResource()
    {
        const string resourceName = "CustomSounds.Bundle.audionetworkhandler";
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            logger.LogError("Asset bundle not found in embedded resources.");
            return null;
        }
        byte[] data = new byte[stream.Length];
        int read = 0;
        while (read < data.Length)
        {
            int n = stream.Read(data, read, data.Length - read);
            if (n <= 0) break;
            read += n;
        }
        AssetBundle bundle = AssetBundle.LoadFromMemory(data);
        if (bundle == null)
        {
            logger.LogError("Failed to load AssetBundle from memory.");
            return null;
        }
        return bundle.LoadAsset<GameObject>("audionetworkhandler");
    }

    public string GetCustomSoundsFolderPath() => Path.Combine(Paths.PluginPath, "CustomSounds");

    public void RevertSounds()
    {
        if (currentSounds == null || currentSounds.Count == 0)
        {
            logger.LogInfo("No sounds to revert.");
            return;
        }
        HashSet<string> restored = new HashSet<string>();
        foreach (string sound in currentSounds)
        {
            int dash = sound.IndexOf('-');
            string name = dash >= 0 ? sound.Substring(0, dash) : sound;
            if (restored.Add(name))
            {
                logger.LogInfo(name + " restored.");
                SoundTool.RestoreAudioClip(name);
            }
        }
        logger.LogInfo("Original game sounds restored.");
    }

    public void ReloadSounds()
    {
        oldSounds = new HashSet<string>(currentSounds);
        currentSounds.Clear();
        modifiedSounds.Clear();
        soundDataList.Clear();
        // Looks in every folder under BepInEx for files inside a "CustomSounds" folder (mod managers put packs in plugins/<pack>/CustomSounds).
        ProcessDirectory(Path.GetDirectoryName(Paths.PluginPath));
    }

    private string GetRelativePathToCustomSounds(string filePath)
    {
        string[] parts = filePath.Split(Path.DirectorySeparatorChar);
        int index = Array.IndexOf(parts, "CustomSounds");
        if (index == -1 || index == parts.Length - 1)
            return "";
        return Path.Combine(parts.Skip(index + 1).ToArray());
    }

    private void ProcessDirectory(string directoryPath)
    {
        string[] directories;
        try
        {
            directories = Directory.GetDirectories(directoryPath, "*", SearchOption.AllDirectories);
        }
        catch (Exception ex)
        {
            logger.LogError($"Couldn't list folders under {directoryPath}: {ex.Message}");
            return;
        }
        foreach (string directory in directories)
            ProcessSoundFiles(directory, Path.GetFileName(directory));
    }

    private static readonly string[] SoundPatterns = { "*.wav", "*.ogg", "*.mp3" };

    private void ProcessSoundFiles(string directoryPath, string packName)
    {
        foreach (string pattern in SoundPatterns)
        {
            foreach (string file in Directory.GetFiles(directoryPath, pattern))
            {
                if (file.Contains("CustomSounds"))
                    ProcessSingleFile(file, packName);
            }
        }
    }

    private void ProcessSingleFile(string file, string packName)
    {
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file);
        (string soundName, float? percentage, string customName) = ParseSoundFileName(fileNameWithoutExtension);
        string folderName = Path.GetFileName(Path.GetDirectoryName(file));
        string audioSource = folderName.EndsWith("-AS", StringComparison.Ordinal) ? folderName.Substring(0, folderName.Length - 3) : null;

        SoundData data = new SoundData
        {
            SoundName = soundName,
            RandomPercentage = percentage,
            CustomName = customName,
            FilePath = file,
            FileExtension = Path.GetExtension(file).TrimStart('.').ToLowerInvariant(),
            PackName = packName,
            AudioSource = audioSource,
            DirectoryPath = Path.GetDirectoryName(file),
            RelativeDirectoryPath = Path.GetDirectoryName(GetRelativePathToCustomSounds(file))
        };

        // v81 fork: a file LCSoundTool can't read is skipped with a warning; before, it stopped the whole reload.
        AudioClip audioClip = SoundTool.GetAudioClip(Path.GetDirectoryName(file), file);
        if (audioClip == null)
        {
            logger.LogWarning($"Couldn't load {file}; skipped.");
            return;
        }
        audioClip.name = fileNameWithoutExtension;

        soundDataList.Add(data);
        currentSounds.Add(data.SoundName);

        StringBuilder message = new StringBuilder("Sound replaced: ").Append(soundName);
        if (percentage.HasValue)
            message.Append($" (Percentage = {percentage.Value * 100f}%)");
        if (!string.IsNullOrEmpty(customName))
            message.Append(" (Custom Name = ").Append(customName).Append(')');
        message.Append(" (File Extension = ").Append(data.FileExtension).Append(')');
        logger.LogInfo(message.ToString());

        if (percentage.HasValue)
        {
            if (audioSource != null)
                SoundTool.ReplaceAudioClip(soundName, audioClip, percentage.Value, audioSource);
            else
                SoundTool.ReplaceAudioClip(soundName, audioClip, percentage.Value);
        }
        else if (audioSource != null)
        {
            SoundTool.ReplaceAudioClip(soundName, audioClip, audioSource);
        }
        else
        {
            SoundTool.ReplaceAudioClip(soundName, audioClip);
        }
    }

    /// <summary>"SoundName-Custom-Words-NN" -> (SoundName, NN/100, "Custom Words"); without a number, no percentage.</summary>
    private (string soundName, float? percentage, string customName) ParseSoundFileName(string fullSoundName)
    {
        string[] parts = Path.GetFileNameWithoutExtension(fullSoundName).Split('-');
        if (int.TryParse(parts[parts.Length - 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
            return (parts[0], number / 100f, string.Join(" ", parts.Skip(1).Take(parts.Length - 2)));
        return (parts[0], null, string.Join(" ", parts.Skip(1)));
    }
}
