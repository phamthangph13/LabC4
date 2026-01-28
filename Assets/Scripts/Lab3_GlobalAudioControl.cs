using UnityEngine;

public class Lab3_GlobalAudioControl : MonoBehaviour
{
    private bool muted = false;
    private bool paused = false;
    private float lastVolume = 1f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            if (muted)
            {
                lastVolume = AudioListener.volume;
                AudioListener.volume = 0f;
            }
            else
            {
                AudioListener.volume = lastVolume;
            }
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            paused = !paused;
            if (paused) AudioListener.pause = true;
            else AudioListener.pause = false;
        }
    }
}