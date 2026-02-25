using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] UIController uIController;
    [SerializeField] ScreenFader screenFader;
    [SerializeField] AudioPlayer audioPlayer;
    public enum Scene
    {
        Title,
        Game,
    }
    public Scene CurrentScene { get; private set; }
    void Start()
    {
        StartCoroutine(screenFader.Fade(0));
    }

    public IEnumerator ChangeScene(Scene scene)
    {
        // フェードを開始
        yield return StartCoroutine(screenFader.Fade(1));
        yield return StartCoroutine(audioPlayer.FadeBGM(0));

        // VisualTreeAssetを切替
        uIController.SetVisualTreeAsset((int)scene);

        // シーン切替
        CurrentScene = scene;
        SceneManager.LoadScene((int)scene);

        // BGM切替
        string tag = string.Empty;
        switch (scene)
        {
        case Scene.Title:
            tag = "Title";
            break;

        case Scene.Game:
            tag = "Game";
            break;
        /*
        case Scene.Result:
            tag = "BGM_Result";
            break;
        */
        }
        audioPlayer.PlaySound(tag);

        // フェードを開始
        StartCoroutine(audioPlayer.FadeBGM(1));
        yield return StartCoroutine(screenFader.Fade(0));
    }
}
