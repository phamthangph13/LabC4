using UnityEngine;
using UnityEngine.Video;

public class Lab5_VideoTrigger : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    void Reset()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (!videoPlayer.isPlaying)
                videoPlayer.Play();
        }
    }
}