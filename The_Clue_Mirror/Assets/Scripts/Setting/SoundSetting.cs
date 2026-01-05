using UnityEngine;
using UnityEngine.UI;

namespace Script.Danyal.Setting
{
    public class SoundSetting : MonoBehaviour
    {
        private static readonly string _firstPlay = "firstplay";
        private static readonly string _musicPref = "Musicpref";
        private static readonly string _sfxpref = "Sfxpefp";

        private int _firstPlayInt;

        [SerializeField] private Slider music;
        [SerializeField] private Slider sfx;

        private float _musicfloat;
        private float _sfxfloat;

        [SerializeField] private AudioSource musicAudioSource;
        [SerializeField] private AudioSource sfxAudioSource;

        void Start()
        {
            //Save Sound
            _firstPlayInt = PlayerPrefs.GetInt(_firstPlay);

            if (_firstPlayInt == 0) 
            {
                _musicfloat = 0.5f;
                music.value = _musicfloat;
                _sfxfloat = 0.5f;
                sfx.value = _sfxfloat;

                PlayerPrefs.GetFloat(_musicPref, _musicfloat);
                PlayerPrefs.GetFloat(_sfxpref, _sfxfloat);
                PlayerPrefs.SetInt(_firstPlay, - 1);
            }
            else
            {
                _musicfloat = PlayerPrefs.GetFloat(_musicPref);
                music.value = _musicfloat;
                _sfxfloat = PlayerPrefs.GetFloat(_sfxpref);
                sfx.value = _sfxfloat;
            }
        }

        public void SavesoundsSetting()
        {
            PlayerPrefs.SetFloat(_musicPref, music.value);
            PlayerPrefs.SetFloat(_sfxpref, sfx.value);
        }


        public void UpdateSounds()
        {
            musicAudioSource.volume = music.value;
            sfxAudioSource.volume = sfx.value;
            SavesoundsSetting();
        }

        public void Click()
        {
            sfxAudioSource.Play();
        }
    }
}
