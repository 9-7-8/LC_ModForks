using UnityEngine;
using System;
using System.IO;
using System.Threading;
using UnityEngine.Networking;

namespace LCSoundTool.Utilities
{
    public static class AudioUtility
    {
        public static byte[] AudioClipToByteArray(AudioClip audioClip, out float[] samples)
        {
            samples = new float[audioClip.samples * audioClip.channels];
            audioClip.GetData(samples, 0);

            byte[] byteArray = new byte[samples.Length * 2];
            const int rescaleFactor = 32767;

            for (int i = 0; i < samples.Length; i++)
            {
                // v81 fork: clamp (loud samples used to wrap around into noise) and write the bytes directly
                // instead of allocating a 2-byte array per sample. Same 16-bit little-endian layout as before.
                float sample = samples[i] < -1f ? -1f : samples[i] > 1f ? 1f : samples[i];
                short value = (short)(sample * rescaleFactor);
                byteArray[i * 2] = (byte)value;
                byteArray[i * 2 + 1] = (byte)(value >> 8);
            }

            return byteArray;
        }

        /// <summary>
        /// Function that let's you load WAV files directly from memory as byte arrays into Unity AudioClips.
        /// </summary>
        /// <param name="fileData">The WAV file in memory, represented as a byte array.</param>
        /// <param name="clipName">The name this AudioClip will be given once loaded and created.</param>
        /// <returns>The clip, or null if the data is too short to be a WAV file.</returns>
        public static AudioClip LoadFromMemory(byte[] fileData, string clipName)
        {
            if (fileData == null || fileData.Length <= 44)
            {
                SoundTool.Instance?.logger.LogWarning($"Can't load {clipName}: the data is too short to be a WAV file.");
                return null;
            }

            // Extract relevant information from the WAV file header
            int channels = BitConverter.ToInt16(fileData, 22);
            int frequency = BitConverter.ToInt32(fileData, 24);
            // Remove the WAV header to get only the audio data
            byte[] audioData = new byte[fileData.Length - 44];
            Array.Copy(fileData, 44, audioData, 0, audioData.Length);

            return ByteArrayToAudioClip(audioData, clipName, channels, frequency);
        }

        public static AudioClip ByteArrayToAudioClip(byte[] byteArray, string clipName, int channels, int frequency)
        {
            if (frequency < 1 || frequency > 48000)
                frequency = 44100;
            if (channels < 1 || channels > 2)
                channels = 1;

            const int bytesPerSample = 2;   // 16-bit

            AudioClip audioClip = AudioClip.Create(clipName, byteArray.Length / bytesPerSample, channels, frequency, false);

            audioClip.SetData(ConvertByteArrayToFloatArray(byteArray), 0);

            return audioClip;
        }

        private static float[] ConvertByteArrayToFloatArray(byte[] byteArray)
        {
            float[] floatArray = new float[byteArray.Length / 2];
            const float rescaleFactor = 32767f;

            for (int i = 0; i < floatArray.Length; i++)
            {
                short value = (short)(byteArray[i * 2] | (byteArray[i * 2 + 1] << 8));
                floatArray[i] = value / rescaleFactor;
            }

            return floatArray;
        }

        public static AudioClip LoadFromDiskToAudioClip(string path, AudioType type)
        {
            AudioClip clip = null;
            // v81 fork: a proper file:// URI, so folder names with '#', '%' or other special characters load too.
            string uri = path;
            try { uri = new Uri(Path.GetFullPath(path)).AbsoluteUri; }
            catch (Exception) { /* keep the plain path, as before */ }

            using (UnityWebRequest uwr = UnityWebRequestMultimedia.GetAudioClip(uri, type))
            {
                uwr.SendWebRequest();

                // we have to wrap tasks in try/catch, otherwise it will just fail silently
                try
                {
                    // The API is synchronous, so wait here; yield the CPU instead of spinning flat out.
                    while (!uwr.isDone)
                        Thread.Yield();

                    if (uwr.result != UnityWebRequest.Result.Success)
                        SoundTool.Instance.logger.LogError($"Failed to load {type} AudioClip from path: {path} Full error: {uwr.error}");
                    else
                        clip = DownloadHandlerAudioClip.GetContent(uwr);
                }
                catch (Exception err)
                {
                    SoundTool.Instance.logger.LogError($"{err.Message}, {err.StackTrace}");
                }
            }

            return clip;
        }
    }
}
