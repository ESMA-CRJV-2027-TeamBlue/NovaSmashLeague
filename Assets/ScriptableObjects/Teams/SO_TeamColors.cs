using UnityEngine;

[CreateAssetMenu(fileName = "SO_TeamColors", menuName = "Scriptable Objects/SO_TeamColors")]
public class SO_TeamColors : ScriptableObject
{
    public Team teamTag;

    public Color primaryColor;
    public Color secondaryColor;
}
