using UnityEngine;

public class Character_Part : MonoBehaviour
{
    public Character Type;

    [HideInInspector] public Animator animator;
    [HideInInspector] public RectTransform rectTransform;
    [HideInInspector] public CanvasGroup canvasGroup;
    
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        animator = GetComponent<Animator>();
        rectTransform = GetComponent<RectTransform>();
    }
}
