using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Unity.STG.Audio;
using Unity.STG.Player;

namespace Unity.STG.Game
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        public enum AudioGroups
        {
            Damage,
            WeaponHit,
            WeaponShoot,
            SpinAttack,
            Pickup,
            WeaponChargeLoop,
            Menu,
            Select,
            BGM,
            EnemyAttack
        }

        public enum AudioVolumeType
        { 
            MasterVolume,
            BGMVolume,
            SFXVolume,
            Num
        }

        [SerializeField] SoundData soundData;
        [SerializeField] GameObject prefab;
        [SerializeField] AudioMixer[] AudioMixers;
        [SerializeField] int AudioObjectCreateCount;

        private ActorManager m_ActorManager;
        private GameObject m_CurrentBGM;
        private const string m_AudioObjectID = "Audio";

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            m_ActorManager = GetComponent<ActorManager>();
            if (!m_ActorManager)
            {
                return;
            }

            bool result = m_ActorManager.CreateObjectPool(
                   m_AudioObjectID,
                   prefab,
                   new AudioFactory(),
                   AudioObjectCreateCount
                   );

            if (!result) Debug.LogError("Audio Object Create Falled");
        }

        //再生
        public void PlaySound(string id, Vector3 position,float spatialBlend,
            float rolloffDistanceMin = 1f,float clipLength = 1.0f)
        {
            var clipInfo = soundData.GetAudioClip(id);

            if (!clipInfo.IsValidData())
            {
                Debug.LogError("AudioClip " + id + " is not Found");
                return;
            }

            if (!m_ActorManager|| m_ActorManager.Get(m_AudioObjectID) == null)
            {
                CreateSound(clipInfo,id,position,spatialBlend,rolloffDistanceMin,clipLength);
                return;
            }

            var actor = m_ActorManager.Get(m_AudioObjectID);
            actor.transform.position = position;
            AudioSource source = actor.GetComponent<AudioSource>();
            source.clip = clipInfo.audioClip;
            source.spatialBlend = spatialBlend;
            source.minDistance = rolloffDistanceMin;
            source.Play();

            source.outputAudioMixerGroup = FindAudioGroup(clipInfo.audioGroup);

            StartCoroutine(ReleaseAudioActor(m_AudioObjectID,actor, clipInfo.audioClip.length * clipLength));
        }

        //UI専用再生
        public void PlayUISound(string id,float spatialBlend = 0.0f,
            float rolloffDistanceMin = 0.0f, float clipLength = 1.0f)
        {
            var clipInfo = soundData.GetAudioClip(id);

            if (!clipInfo.IsValidData())
            {
                Debug.LogError("AudioClip " + id + " is not Found");
                return;
            }

            if (!m_ActorManager || m_ActorManager.Get(m_AudioObjectID) == null)
            {
                CreateSound(clipInfo, id, transform.position, spatialBlend, rolloffDistanceMin, clipLength);
                return;
            }

            var actor = m_ActorManager.Get(m_AudioObjectID);
            actor.transform.position = PlayerController.m_Player.transform.position;
            AudioSource source = actor.GetComponent<AudioSource>();
            source.clip = clipInfo.audioClip;
            source.spatialBlend = spatialBlend;
            source.minDistance = rolloffDistanceMin;
            source.Play();

            source.outputAudioMixerGroup = FindAudioGroup(clipInfo.audioGroup);

            StartCoroutine(ReleaseAudioActor(m_AudioObjectID, actor, clipInfo.audioClip.length * clipLength));
        }

        //オーディオ再生用のオブジェクトを作成
        public GameObject CreateSound(SoundData.AudioDataInfo clipInfo, string id, Vector3 position, float spatialBlend,
            float rolloffDistanceMin = 1f, float clipLength = 1.0f,bool isLoop = false)
        {
            GameObject impactSfxInstance = new GameObject();
            impactSfxInstance.transform.position = position;
            var source = impactSfxInstance.AddComponent<AudioSource>();
            source.clip = clipInfo.audioClip;
            source.spatialBlend = spatialBlend;
            source.minDistance = rolloffDistanceMin;
            source.Play();

            source.outputAudioMixerGroup = FindAudioGroup(clipInfo.audioGroup);

            if (!isLoop)
            {
                Destroy(impactSfxInstance, clipInfo.audioClip.length * clipLength);
            }
            else
            {
                source.loop = true;
            }

            return impactSfxInstance;
        }

        public void PlayBGM(string id)
        {
            var clipInfo = soundData.GetAudioClip(id);

            if (!clipInfo.IsValidData())
            {
                Debug.LogError("AudioClip " + id + " is not Found");
                return;
            }

            //現在再生中のBGMを止める
            if (m_CurrentBGM != null)
            {
                StopBGM();
            }
            //BGM再生
            m_CurrentBGM = CreateSound(clipInfo, id, new Vector3(), 0.0f, 0.0f,1.0f,true);
        }

        public void StopBGM()
        {
            if (!m_CurrentBGM) return;

            var audio = m_CurrentBGM.GetComponent<AudioSource>();
            audio.Stop();

            Destroy(m_CurrentBGM);
            m_CurrentBGM = null;
        }

        public AudioMixerGroup[] FindMatchingGroups(string subPath)
        {
            for (int i = 0; i < AudioMixers.Length; i++)
            {
                AudioMixerGroup[] results = AudioMixers[i].FindMatchingGroups(subPath);
                if (results != null && results.Length != 0)
                {
                    return results;
                }
            }

            return null;
        }

        public AudioMixerGroup FindAudioGroup(AudioGroups group)
        {
            var groups = FindMatchingGroups(group.ToString());

            if (groups.Length > 0)
                return groups[0];

            Debug.LogWarning(group.ToString() + " is not found");
            return null;
        }

        private IEnumerator ReleaseAudioActor(string id,Actor actor,float delay)
        {
            yield return new WaitForSeconds(delay);

            m_ActorManager.Release(id,actor);
        }

        public void SetVolume(AudioVolumeType volumeType, float value)
        {
            SetVolume(volumeType.ToString(),value);
        }

        //音量調整
        void SetVolume(string parameterName, float value)
        {
            value = Mathf.Clamp(value,0,100);
            float db = Mathf.Lerp(-80f,0f,value/100f);
            if (!AudioMixers[0].SetFloat(parameterName, db))
            {
                Debug.Log($"Parameter '{parameterName}' is not found");
            }
        }
        public float GetVolume(AudioVolumeType volumeType)
        {
            return GetVolume(volumeType.ToString());
        }

        float GetVolume(string parameterName)
        {
            float value = 0;
            if (!AudioMixers[0].GetFloat(parameterName, out value))
            {
                Debug.Log($"Parameter '{parameterName}' is not found");
                return 0.0f;
            }

            return Mathf.InverseLerp(-80f,0,value) * 100f;
        }

        public int GetVolumeTypeNum()
        {
            return (int)AudioVolumeType.Num;
        }
    }
}
