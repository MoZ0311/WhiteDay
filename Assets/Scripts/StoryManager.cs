using UnityEngine;
using System.Collections;

public class StoryManager : MonoBehaviour
{
    [SerializeField] GameUIManager gameUIManager;
    [SerializeField] Typewriter typewriter;
    [SerializeField] UIAnimator uIAnimator;
    bool isSuccess;

    public IEnumerator TalkStory(float targetRatio)
    {
        uIAnimator.Girl.RemoveFromClassList("moved");

        yield return new WaitUntil(() => uIAnimator.HasMoved);

        yield return typewriter.SetText("はいこれ");

        // チョコレートを貰う

        yield return typewriter.SetText($"ホワイトデーには<color=#E53935>{targetRatio}倍</color>のお返し、\n期待してるから!");

        gameUIManager.MoveToKitchen();

    }
    public IEnumerator TalkResult(float finalRatio)
    {
        typewriter.MoveBubble();
        yield return typewriter.SetText("プレゼントありがとう");
        yield return typewriter.SetText("じゃあ、<color=#E53935>計測</color>するね");

        float errorRatio = finalRatio - gameUIManager.TargetRatio;

        string result = finalRatio.ToString("f2");
        string error = errorRatio.ToString("f2");

        yield return typewriter.ShowResult(result, error);

        isSuccess = true;
        if (finalRatio < 1.00f)
        {
            isSuccess = false;
            yield return typewriter.SetText("・・・・・");
            yield return typewriter.SetText("さすがに等倍では返そうよ");
        }
        else if (Mathf.Abs(errorRatio) < 0.1f)
        {
            yield return typewriter.SetText("いいの!?");
            yield return typewriter.SetText("ありがとう!!\n大好き!!");
        }
        else if (Mathf.Abs(errorRatio) < 0.25f)
        {
            yield return typewriter.SetText("うーん・・・\nまあ合格点かな");
            yield return typewriter.SetText("ありがとね");
        }
        else
        {
            isSuccess = false;
            if (errorRatio < 0)
            {
                yield return typewriter.SetText("え・・・");
                yield return typewriter.SetText("少なくない?");
            }
            else
            {
                yield return typewriter.SetText("うーん・・・\nちょっと重いかも");
                yield return typewriter.SetText("ごめんね?");
            }
        }

        // 結果発表
        gameUIManager.ShowGameOver(isSuccess);

    }
}
