using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InGame_MenuBox : MonoBehaviour
{
    [SerializeField] private Button skipButton;
    [SerializeField] private TextMeshProUGUI skipText;

    public void SkipEnabled(bool skip)
    {
        skipButton.interactable = skip;
        skipText.color = skip ? Color.white : Color.gray;
    }
}
