using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class Typewriter : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float typeSpeed = 0.1f;
    [SerializeField] float waitTimer = 0.35f;
    [SerializeField] float resultDelay = 3.0f;
    UIController uIController;
    VisualElement station;
    VisualElement speechBubble;
    Label speechText;
    Label resultText;
    Label errorText;
    void Awake()
    {
        GameObject UI = GameObject.Find("UI");
        uIController = UI.GetComponent<UIController>();

        var root = uIController.UIDocument.rootVisualElement;
        station = root.Q<VisualElement>("Station");
        speechBubble = root.Q<VisualElement>("SpeechBubble");
        speechText = root.Q<Label>("SpeechText");
        resultText = root.Q<Label>("Result");
        errorText = root.Q<Label>("ErrorText");
    }

    public IEnumerator SetText(string text)
    {
        // フキダシの表示
        if (speechBubble.resolvedStyle.display == DisplayStyle.None)
        {
            speechBubble.style.display = DisplayStyle.Flex;
        }

        speechText.text = string.Empty;

        for (int i = 0; i < text.Length; ++i)
        {
            // カラータグがあれば、タグの終わりまで探す
            if (text[i] == '<')
            {
                // '>'が見つかるまでインデックスを探す
                int endIndex = text.IndexOf('>', i);
                if (endIndex != -1)
                {
                    speechText.text += text.Substring(i, endIndex - i + 1);
                    i = endIndex;

                    // 次のループへ
                    continue;
                }
            }

            speechText.text += text[i];
            yield return new WaitForSeconds(typeSpeed);
        }

        yield return new WaitForSeconds(waitTimer);
    }

    public IEnumerator ShowResult(string result, string error)
    {
        resultText.style.display = DisplayStyle.Flex;
        float timer = resultDelay;
        while (timer > 0)
        {
            float ramdom = Random.Range(0.00f, 99.99f);
            resultText.text = ramdom.ToString("f2") + "倍!!!";
            timer -= Time.deltaTime;

            yield return null;
        }
        resultText.text = $"{result}倍!!!";
        errorText.text = $"誤差{error}";
    }

    public void MoveBubble()
    {
        // フキダシの移動
        station.Add(speechBubble);
    }
}
