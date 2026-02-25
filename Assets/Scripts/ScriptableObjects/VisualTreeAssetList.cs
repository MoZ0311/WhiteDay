using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "VisualTreeAssetList", menuName = "Scriptable Objects/VisualTreeAssetList")]
public class VisualTreeAssetList : ScriptableObject
{
    [field: SerializeField]
    public List<UI> UIList { get; private set; }
}

[System.Serializable]
public class UI
{
    [field: SerializeField]
    public VisualTreeAsset VisualTreeAsset { get; private set; }
}