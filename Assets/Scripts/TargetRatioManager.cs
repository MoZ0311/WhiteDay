using UnityEngine;

public class TargetRatioManager : MonoBehaviour
{
    public float TargetRatio { get; private set; }
    public void SetTargetRatio()
    {
        TargetRatio = Random.Range(1.0f, 3.0f);
        string targetRatioF2 = TargetRatio.ToString("f2");
        TargetRatio = float.Parse(targetRatioF2);
    }
}
