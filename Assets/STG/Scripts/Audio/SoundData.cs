using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;

namespace Unity.STG.Audio
{

    [CreateAssetMenu(menuName = "ScriptableObject/Data/SoundData")]
    public class SoundData : ScriptableObject
    {
        [System.Serializable]
        public struct AudioDataInfo
        {
            public string id;
            public AudioClip audioClip;
            public AudioManager.AudioGroups audioGroup;

            public bool IsValidData()
            {
                return id != default;
            }
        }

        [SerializeField]
        List<AudioDataInfo> audioDatas;

        public AudioDataInfo GetAudioClip(string id)
        {
            foreach (var audioData in audioDatas)
            {
                if (audioData.id == id)
                {
                    return audioData;
                }
            }

            return default;
        }
    }
}

