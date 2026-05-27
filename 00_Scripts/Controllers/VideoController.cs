using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using static UnityEngine.Rendering.DebugUI;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public RawImage converterImage;
    public VideoClip[] clips;
    bool isWaitingForVideoEnd;

    public void SetVideo(int value)
    {
        //if(videoPlayer.isPlaying)
        //{
        //    PlayVideo(value);
        //    return;
        //}

        InGame.Instance.fade.FadeOut(1, 1, () =>
        {
            InGame.Instance.m_HideController.SetActive(true);
            InGame.Instance.fade.FadeIn(0, 0);
            PlayVideo(value);
        });
    }

    void PlayVideo(int value)
    {
        videoPlayer.Stop();
        videoPlayer.targetTexture.Release();
        converterImage.gameObject.SetActive(true);
        videoPlayer.clip = clips[value];
        videoPlayer.frame = 0;
        videoPlayer.Play();
    }

    public void CheckOver()
    {
        videoPlayer.Stop();
        converterImage.gameObject.SetActive(false);
        InGame.Instance.m_HideController.SetActive(false);

        InGame.Instance.fade.FadeIn(2, 2);
    }
}
