using UnityEngine;
using UnityEngine.UIElements;

public class SpriteComparer : MonoBehaviour
{
    const float ALPHA_THRESHOULD = 0.01f;   // 透明とみなすα値の閾値

    public float CompareSpriteArea(VisualElement referenceObject, VisualElement returnObject)
    {
        float referenceArea = GetSpriteArea(referenceObject);
        float returnArea = GetSpriteArea(returnObject);

        float objectRatio = returnArea / referenceArea;

        return objectRatio;
    }

    float GetSpriteArea(VisualElement visualElement)
    {
        // VisualElementのSprite要素を取得
        Sprite sprite = visualElement.resolvedStyle.backgroundImage.sprite;

        // 大きさを取得
        Vector2 scale = visualElement.resolvedStyle.scale.value;

        // 不透明ピクセル数を取得
        int opaquePixelCount = GetOpaquePixels(visualElement.resolvedStyle.backgroundImage.sprite);

        // 不透明ピクセル数をUnityユニット面積に変換
        float opaqueArea = opaquePixelCount / (sprite.pixelsPerUnit * sprite.pixelsPerUnit);

        // スケールを適用
        float finalArea = opaqueArea * Mathf.Abs(scale.x * scale.y);

        return finalArea;
    }

    int GetOpaquePixels(Sprite sprite)
    {
        // 対象スプライトのテクスチャと矩形を取得
        Texture2D texture = sprite.texture;
        Rect spriteRect = sprite.rect;

        // 透明でないピクセルの数
        int opaquePixelCount = 0;

        // スプライトの矩形内の全てのピクセルを配列に格納
        Color[] pixels = texture.GetPixels(
            Mathf.FloorToInt(spriteRect.x),
            Mathf.FloorToInt(spriteRect.y),
            Mathf.FloorToInt(spriteRect.width),
            Mathf.FloorToInt(spriteRect.height)
        );

        // 取得したピクセル配列をループ
        for (int i = 0; i < pixels.Length; ++i)
        {
            // 不透明度が閾値以上であれば、カウント増加
            if (pixels[i].a > ALPHA_THRESHOULD)
            {
                opaquePixelCount++;
            }
        }

        return opaquePixelCount;
    }
}
