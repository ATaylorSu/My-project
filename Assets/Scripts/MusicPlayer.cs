using UnityEngine;
using UnityEngine.Audio;

public class MusicPlayer : MonoBehaviour
{
    // 引用空对象上的AudioSource组件（可在Inspector手动赋值，或自动获取）
    [Tooltip("拖拽空对象上的AudioSource组件到这里，或留空自动获取")]
    public AudioSource audioSource;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();

            // 检查是否存在AudioSource组件，避免报错
            if (audioSource == null)
            {
                Debug.LogError("MusicPlayer: 空对象上没有AudioSource组件！请添加后再运行。");
            }
        }
    }

    // 播放音乐（若未播放则开始，若已暂停则继续）
    public void PlayMusic()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    // 暂停音乐
    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    // 停止音乐（回到开头）
    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    // 切换音乐播放/暂停状态
    public void TogglePlayPause()
    {
        if (audioSource == null) return;

        if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.Play();
        }
    }

    // 调整音量
    public void SetVolume(float volume)
    {
        if (audioSource != null)
        {
            audioSource.volume = Mathf.Clamp01(volume);
        }
    }
}