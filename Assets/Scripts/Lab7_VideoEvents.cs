using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class Lab7_VideoEvents : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject endUI;      // Panel/UI hiện khi video kết thúc

    [Header("Optional Scene Load")]
    [SerializeField] private string sceneToLoad = ""; // Nếu để trống -> chỉ hiện UI

    private void Reset()
    {
        // Tự động gán nếu script gắn cùng GameObject với VideoPlayer
        if (videoPlayer == null) videoPlayer = GetComponent<VideoPlayer>();
    }

    private void Start()
    {
        if (endUI != null) endUI.SetActive(false);

        if (videoPlayer == null)
        {
            Debug.LogError("Lab7_VideoEvents: videoPlayer is not assigned!");
            enabled = false;
            return;
        }

        // Đăng ký events
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnFinished;

        // Chuẩn bị trước để mượt (khi xong sẽ gọi OnPrepared)
        videoPlayer.Prepare();
    }

    private void OnPrepared(VideoPlayer vp)
    {
        // Auto play khi chuẩn bị xong (để thấy event prepareCompleted hoạt động)
        vp.Play();
    }

    private void OnFinished(VideoPlayer vp)
    {
        // Hiện UI khi video kết thúc
        if (endUI != null) endUI.SetActive(true);

        // Nếu có sceneToLoad -> chuyển scene
        if (!string.IsNullOrWhiteSpace(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnDestroy()
    {
        if (videoPlayer == null) return;

        // Huỷ đăng ký để tránh leak/duplicate callback
        videoPlayer.prepareCompleted -= OnPrepared;
        videoPlayer.loopPointReached -= OnFinished;
    }
}