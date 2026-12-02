using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace LCSoundTool.Utilities
{
    public static class Extensions
    {
        public static bool ContainsThisRandomAudioClip(this List<RandomAudioClip> list, RandomAudioClip thisClip)
        {
            if (thisClip == null || thisClip.clip == null)
                return false;
            string name = thisClip.clip.GetName();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].clip != null && list[i].chance == thisClip.chance && list[i].clip.GetName() == name)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool UsedByAnimationEventScript(this AudioSource source)
        {
            PlayAudioAnimationEvent result = source.transform.root.GetComponentInChildren<PlayAudioAnimationEvent>();

            if (result != null)
            {
                return result.audioToPlay == source || result.audioToPlayB == source;
            }

            return false;
        }
    }
}
