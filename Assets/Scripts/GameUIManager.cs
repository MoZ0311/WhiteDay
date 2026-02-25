using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] float increaseAmount = 0.1f;
    [SerializeField] SpriteComparer spriteComparer;
    [SerializeField] StoryManager storyManager;
    public float TargetRatio { get; private set; }
    UIController uIController;
    SceneChanger sceneChanger;
    TargetRatioManager targetRatioManager;
    TargetObjectManager targetObjectManager;
    VisualElement background;
    VisualElement descriptionWindow;
    VisualElement windowGroupe;
    VisualElement referenceWindow;
    VisualElement returnWindow;
    VisualElement referenceObject;
    VisualElement returnObject;
    Label dumpedText;
    Label marriedText;
    Label targetText;
    Button judgeButton;
    Button expandButton;
    Button okButton;
    bool isExpanding;
    bool canExpand;
    bool isWaitingJudge;
    void Awake()
    {
        // スクリプトを検索、取得
        GameObject UI = GameObject.Find("UI");
        uIController = UI.GetComponent<UIController>();
        sceneChanger = UI.GetComponent<SceneChanger>();
        targetRatioManager = UI.GetComponent<TargetRatioManager>();
        targetObjectManager = UI.GetComponent<TargetObjectManager>();

        // VisualElementを取得
        var root = uIController.UIDocument.rootVisualElement;
        background = root.Q<VisualElement>("Background");
        descriptionWindow = root.Q<VisualElement>("Description");
        windowGroupe = root.Q<VisualElement>("ObjectWindowGroupe");
        referenceWindow = root.Q<VisualElement>("ReferenceWindow");
        returnWindow = root.Q<VisualElement>("ReturnWindow");

        referenceObject = root.Q<VisualElement>("Chocolate");
        returnObject = root.Q<VisualElement>("Cookie");

        targetText = root.Q<Label>("Target");
        dumpedText = root.Q<Label>("DumpedText");
        marriedText = root.Q<Label>("MarriedText");

        judgeButton = root.Q<Button>("JudgeButton");
        expandButton = root.Q<Button>("ExpandButton");
        okButton = root.Q<Button>("OKButton");

        // クリックイベントを登録
        judgeButton.clickable.clicked += () => MoveToStation();
        okButton.clickable.clicked += () => StartCoroutine(sceneChanger.ChangeScene(SceneChanger.Scene.Title));

        // TransitionEndEvent を登録
        background.RegisterCallback<TransitionEndEvent>(OnTransitionEnd);
    }

    void Start()
    {
        targetObjectManager.SetRandomObject();
        targetRatioManager.SetTargetRatio();
        TargetRatio = targetRatioManager.TargetRatio;
        StartCoroutine(storyManager.TalkStory(TargetRatio));
        targetText.text = $"要求:{TargetRatio}倍";
    }

    void Update()
    {
        if (isExpanding)
        {
            returnObject.transform.scale += increaseAmount * Time.deltaTime * Vector3.one ;
        }
    }

    public void MoveToKitchen()
    {
        windowGroupe.AddToClassList("moved");
        background.AddToClassList("kitchen");

        Invoke(nameof(ShowElements), 1.0f);
    }

    void MoveToStation()
    {
        background.AddToClassList("station");
        descriptionWindow.AddToClassList("moved");
        referenceWindow.AddToClassList("moved");
        returnWindow.AddToClassList("moved");

        judgeButton.style.display = DisplayStyle.None;
        canExpand = false;

        isWaitingJudge = true;
    }

    void ShowElements()
    {
        windowGroupe.RemoveFromClassList("moved");
        referenceWindow.RemoveFromClassList("moved");
        returnWindow.RemoveFromClassList("moved");

        returnWindow.style.display = DisplayStyle.Flex;
        judgeButton.style.display = DisplayStyle.Flex;
        canExpand = true;
    }

    void OnTransitionEnd(TransitionEndEvent endEvent)
    {
        if (endEvent.target == background)
        {
            // Background コンポーネントの移動終了
            if (isWaitingJudge)
            {
                float ratio = spriteComparer.CompareSpriteArea(referenceObject, returnObject);
                StartCoroutine(storyManager.TalkResult(ratio));
            }
        }
    }

    public void ShowGameOver(bool isSuccess)
    {
        okButton.style.display = DisplayStyle.Flex;
        if (isSuccess)
        {
            marriedText.RemoveFromClassList("hidden");
        }
        else
        {
            dumpedText.RemoveFromClassList("hidden");
        }
    }

    public void OnExpand(InputAction.CallbackContext callbackContext)
    {
        if (canExpand)
        {
            isExpanding = callbackContext.performed;
        }
    }
}
