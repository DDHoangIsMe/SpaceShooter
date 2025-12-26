using UnityEngine;

[CreateAssetMenu(fileName = "LongTextLoad", menuName = "Custom/LongTextLoad")]
public class LongTextLoad : ScriptableObject
{
    // [TextArea(10, 100)]
    public string ContentPolicy, ContentTerm;
}