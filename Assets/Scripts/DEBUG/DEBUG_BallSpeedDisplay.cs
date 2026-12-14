using TMPro;
using UnityEngine;

public class DEBUG_BallSpeedDisplay : MonoBehaviour
{
    private BallBody _ballBody;
    private TextMeshProUGUI _text;
    
    void Start()
    {
        _ballBody = FindAnyObjectByType<BallBody>();
        if(_ballBody)
            _ballBody.OnSpeedLevelChanged.AddListener(OnSpeedLevelChanged);
        else
        {
            Debug.LogWarning("No Ball Found");
        }
        _text = GetComponent<TextMeshProUGUI>();
    }

    private void OnSpeedLevelChanged(int newSpeedLevel, int maxSpeedLevel)
    {
        _text.text = $"Ball speed: {newSpeedLevel+1} / {maxSpeedLevel}";
    }
}
