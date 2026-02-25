using UnityEngine;
using System.Collections;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] AudioList audioList;
    [SerializeField] AudioSource BGM;
    [SerializeField] float fadeDuration = 0.5f;
    AudioClip audioClip;

    void Start()
    {
        PlaySound("Title");
    }

    public void PlaySound(string tag)
    {
        audioClip = GetAudioClip(tag);

        if (audioClip == null)
        {
            Debug.LogError("指定されたAudioClipが見つかりません");
        }

        BGM.clip = audioClip;
        BGM.volume = 100;
        BGM.Play();
    }

    AudioClip GetAudioClip(string tag)
    {
        //SoundSO内の要素を全て比較し、一致するタグがあった時点でそのタグに紐づくAudioClipファイルを出力
        foreach (Audio audio in audioList.Audiolist)
        {
            if (audio.Tag == tag)
            {
                return audio.AudioClip;
            }
        }

        //一致する要素がなかった場合、nullでreturn
        return null;
    }

    public IEnumerator FadeBGM(float targetVolume)
    {
        float currentVolume = BGM.volume;
        while (!Mathf.Approximately(currentVolume, targetVolume))
        {
            float changePerFrame = Time.deltaTime / fadeDuration;
            currentVolume = Mathf.MoveTowards(currentVolume, targetVolume, changePerFrame);
            BGM.volume = currentVolume;
            yield return null;
        }
    }
}
