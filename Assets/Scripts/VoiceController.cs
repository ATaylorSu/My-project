using UnityEngine;
using UnityEngine.Audio;

public class VoiceController : MonoBehaviour
{
    // 引用空对象上的AudioSource组件（语音播放核心）
    [Tooltip("自动关联当前空对象上的AudioSource，无需手动拖拽")]
    private AudioSource voiceSource;

    // 可设置多个语音片段（例如不同的台词、旁白），在Inspector中添加
    [Tooltip("添加需要播放的语音片段（AudioClip）")]
    public AudioClip[] voiceClips;

    void Start()
    {
        // 自动获取空对象上的AudioSource组件
        voiceSource = GetComponent<AudioSource>();

        // 检查是否存在AudioSource组件，避免报错
        if (voiceSource == null)
        {
            Debug.LogError("VoiceController：空对象上未添加AudioSource组件！请先添加组件。");
        }
    }

    /// <summary>
    /// 播放当前设置的语音片段（需先在AudioSource中指定Clip，或通过PlaySpecificVoice设置）
    /// </summary>
    public void PlayVoice()
    {
        if (voiceSource == null) return;

        if (!voiceSource.isPlaying) // 仅在未播放时触发
        {
            voiceSource.Play();
        }
    }

    /// <summary>
    /// 暂停当前播放的语音
    /// </summary>
    public void PauseVoice()
    {
        if (voiceSource == null) return;

        if (voiceSource.isPlaying) // 仅在播放时触发
        {
            voiceSource.Pause();
        }
    }

    /// <summary>
    /// 停止当前语音（回到开头）
    /// </summary>
    public void StopVoice()
    {
        if (voiceSource == null) return;

        voiceSource.Stop();
    }

    /// <summary>
    /// 播放指定索引的语音片段（从voiceClips数组中选择）
    /// </summary>
    /// <param name="clipIndex">语音片段在数组中的索引（从0开始）</param>
    public void PlaySpecificVoice(int clipIndex)
    {
        if (voiceSource == null || voiceClips == null || voiceClips.Length == 0) return;

        // 检查索引是否有效（避免数组越界）
        if (clipIndex >= 0 && clipIndex < voiceClips.Length)
        {
            voiceSource.clip = voiceClips[clipIndex]; // 切换语音片段
            voiceSource.Play(); // 播放新片段
        }
        else
        {
            Debug.LogWarning($"VoiceController：索引{clipIndex}无效，语音片段数组长度为{voiceClips.Length}");
        }
    }

    /// <summary>
    /// 调节语音音量（0~1范围，可绑定到Slider组件）
    /// </summary>
    /// <param name="volume">音量值（0=静音，1=最大）</param>
    public void SetVoiceVolume(float volume)
    {
        if (voiceSource == null) return;

        voiceSource.volume = Mathf.Clamp01(volume); // 确保音量在0~1之间
    }
}