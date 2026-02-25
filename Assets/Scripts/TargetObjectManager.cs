using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TargetObjectManager : MonoBehaviour
{
    [SerializeField] List<Sprite> chocolates;
    [SerializeField] List<Sprite> cookies;
    UIController uIController;
    VisualElement chocolate;
    VisualElement cookie;
    enum Shape
    {
        Box,
        Heart,
        Circle,

        SHAPE_MAX   // 要素数取得のダミー
    }

    void Awake()
    {
        // スクリプトを検索、取得
        GameObject UI = GameObject.Find("UI");
        uIController = UI.GetComponent<UIController>();
    }

    public void SetRandomObject()
    {
        var root = uIController.UIDocument.rootVisualElement;
        chocolate = root.Q<VisualElement>("Chocolate");
        cookie = root.Q<VisualElement>("Cookie");

        int index = Random.Range((int)Shape.Box, (int)Shape.SHAPE_MAX);
        chocolate.style.backgroundImage = new StyleBackground(chocolates[index]);

        index = Random.Range((int)Shape.Box, (int)Shape.SHAPE_MAX);
        cookie.style.backgroundImage = new StyleBackground(cookies[index]);
    }
}
