using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] UIDocument uIDocument;
    [SerializeField] float fadeDuration = 0.3f;

    VisualElement cover;

    void Awake()
    {
        // rootの取得
        var root = uIDocument.rootVisualElement;
        cover = root.Q<VisualElement>();
    }

    public IEnumerator Fade(float targetOpacity)
    {
        // フェード開始時点で、画面へのインタラクトは不可
        cover.style.display = DisplayStyle.Flex;

        // 現在のカバーの透明度を取得
        float currentOpacity = cover.resolvedStyle.opacity;

        // 現在値と目標値が近似するまでループ
        while (!Mathf.Approximately(currentOpacity, targetOpacity))
        {
            float changeValue = Time.deltaTime / fadeDuration;
            currentOpacity = Mathf.MoveTowards(currentOpacity, targetOpacity, changeValue);
            cover.style.opacity = currentOpacity;
            yield return null;
        }

        // 明転後、インタラクト可能に
        if (targetOpacity == 0)
        {
            cover.style.display = DisplayStyle.None;
        }
    }
}
