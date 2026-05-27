using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Animator))]
public class MouseStateAnimator : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [Header("Animator Trigger Names")]
    [SerializeField] private string normalTrigger = "Normal";
    [SerializeField] private string highlightedTrigger = "Highlighted";
    [SerializeField] private string pressedTrigger = "Pressed";

    private Animator _anim;
    private bool _isHover;
    private bool _isPressed;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        SetStateNormal();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHover = true;
        Main_Mng.Instance.PlaySound(Resources.Load<AudioClip>("Sound/Common_UI_Button_Hover"));
        if (_isPressed) return;          
        SetStateHighlighted();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHover = false;
        if (_isPressed) return;          
        SetStateNormal();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        Main_Mng.Instance.PlaySound(Resources.Load<AudioClip>("Sound/Common_UI_Base 02"));
        
        _isPressed = true;
        SetStatePressed();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        _isPressed = false;

        if (_isHover) SetStateHighlighted();
        else SetStateNormal();
    }

    private void SetStateNormal() => Fire(normalTrigger);
    private void SetStateHighlighted() => Fire(highlightedTrigger);
    private void SetStatePressed() => Fire(pressedTrigger);

    private void Fire(string trigger)
    {
        if (string.IsNullOrEmpty(trigger)) return;

        _anim.ResetTrigger(normalTrigger);
        _anim.ResetTrigger(highlightedTrigger);
        _anim.ResetTrigger(pressedTrigger);

        _anim.SetTrigger(trigger);
    }
}