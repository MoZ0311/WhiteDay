using UnityEngine;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{
    [Header("UI_Resources")]
    [field: SerializeField] public UIDocument UIDocument { get; private set; }
    [SerializeField] VisualTreeAssetList visualTreeAssetList;

    static public UIController instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetVisualTreeAsset(int index)
    {
        UIDocument.visualTreeAsset = visualTreeAssetList.UIList[index].VisualTreeAsset;
    }
}
