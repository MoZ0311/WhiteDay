using UnityEngine;
using UnityEngine.UIElements;
public class TitleUIManager : MonoBehaviour
{
    UIController uIController;
    SceneChanger sceneChanger;
    Button startButton;
    void Awake()
    {
        // スクリプトを検索、取得
        GameObject UI = GameObject.Find("UI");
        uIController = UI.GetComponent<UIController>();
        sceneChanger = UI.GetComponent<SceneChanger>();

        // VisualElementを検索、取得
        var root = uIController.UIDocument.rootVisualElement;
        startButton = root.Q<Button>("StartButton");

        // クリックイベント登録
        startButton.clickable.clicked += () => StartCoroutine(sceneChanger.ChangeScene(SceneChanger.Scene.Game));
    }
}
