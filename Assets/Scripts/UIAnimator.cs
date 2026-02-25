using UnityEngine;
using UnityEngine.UIElements;

public class UIAnimator : MonoBehaviour
{
    [SerializeField] Sprite[] girlSprites;
    [SerializeField] float animationSpeed;
    UIController uIController;
    public VisualElement Girl { get; private set; }
    float animationTimer = 0;
    int animationIndex = 0;
    public bool HasMoved { get; private set; } = false;
    void Awake()
    {
        GameObject UI = GameObject.Find("UI");
        uIController = UI.GetComponent<UIController>();

        var root = uIController.UIDocument.rootVisualElement;
        Girl = root.Q<VisualElement>("Girl");

        // TransitionEndEventの登録
        Girl.RegisterCallback<TransitionEndEvent>(OnTransitionEnd);
    }

    void Update()
    {
        animationTimer += Time.deltaTime * animationSpeed;
        animationIndex = (int)animationTimer;

        if (animationIndex >= girlSprites.Length)
        {
            animationIndex = 0;
            animationTimer = 0.0f;
        }

        Girl.style.backgroundImage = new StyleBackground(girlSprites[animationIndex]);
    }

    void OnTransitionEnd(TransitionEndEvent endEvent)
    {
        if (endEvent.target == Girl)
        {
            // VisualElement(Girl)の移動終了
            HasMoved = true;
        }
    }
}
