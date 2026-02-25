using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioList", menuName = "Scriptable Objects/AudioList")]
public class AudioList : ScriptableObject
{
    [field: SerializeField] public List<Audio> Audiolist { get; private set; }
}

[System.Serializable]
public class Audio
{
    [field: SerializeField] public string Tag { get; private set; }
    [field:SerializeField] public AudioClip AudioClip { get; private set; }
}