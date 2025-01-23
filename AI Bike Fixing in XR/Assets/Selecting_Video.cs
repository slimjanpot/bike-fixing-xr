using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Selecting_Video : MonoBehaviour
{

    public VideoPlayer videoPlayer; // The VideoPlayer component
    public KeyCode playKey = KeyCode.Space; // Key to play the video

    [Header("Remove")]
    public VideoClip videoClipRemove;
    public KeyCode playRemove;
    public Button buttonRemove;
    [Header("Find")]
    public VideoClip videoClipFind;
    public KeyCode playFind;
    public Button buttonFind;
    [Header("Repair")]
    public VideoClip videoClipRepair;
    public KeyCode playRepair;
    public Button buttonRepair;
    [Header("Remount")]
    public VideoClip videoClipRemount;
    public KeyCode playRemount;
    public Button buttonRemount;

    // Start is called before the first frame update
    void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.clip = videoClipRemove;
        }

        if (buttonRemove != null) buttonRemove.onClick.AddListener(() => PlayingVideo(videoClipRemove));
        if (buttonFind != null) buttonFind.onClick.AddListener(() => PlayingVideo(videoClipFind));
        if (buttonRepair != null) buttonRepair.onClick.AddListener(() => PlayingVideo(videoClipRepair));
        if (buttonRemount != null) buttonRemount.onClick.AddListener(() => PlayingVideo(videoClipRemount));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(playKey) && videoPlayer != null)
        {
            PlayVideo();
        }
        if (Input.GetKeyDown(playRemove)) PlayingVideo(videoClipRemove);
        if (Input.GetKeyDown(playFind)) PlayingVideo(videoClipFind);
        if (Input.GetKeyDown(playRepair)) PlayingVideo(videoClipRepair);
        if (Input.GetKeyDown(playRemount)) PlayingVideo(videoClipRemount);
    }
    private void PlayingVideo(VideoClip clip)
    {
        if (videoPlayer == null || clip == null) return;

        // Swap the video clip and play it
        videoPlayer.clip = clip;

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Stop(); // Stop current video before switching
        }

        videoPlayer.Play();
    }
    private void PlayVideo()
    {
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
        }
        else
        {
            videoPlayer.Play();
        }
    }
}
