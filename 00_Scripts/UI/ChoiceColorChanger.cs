using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class ChoiceColorChanger : MonoBehaviour, 
    IPointerEnterHandler, 
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    public int m_ChoiceValue;
    public string m_ChoiceTemp;
    private Image targetImage;
    private TMP_Text targetText;

    Choice_Controller controller;
    Animator animator;

    [Header("## Colors")]
    [SerializeField] private Sprite imageNormal;
    [SerializeField] private Sprite imageHover;
    [SerializeField] private Color textNormal = Color.white;
    [SerializeField] private Color textHover = Color.black;

    bool inObject;

    void Awake()
    {
        animator = GetComponent<Animator>();
        targetImage = GetComponent<Image>();
        targetText = GetComponentInChildren<TMP_Text>();
        
        ApplyNormal();
    }

    public void SetAnimation(bool Press)
    {
        animator.Play(Press ? "Press" : "NonePress");
    }

    public void SetValue(int value, Choice_Controller m_Controller)
    {
        m_ChoiceValue = value;
        controller = m_Controller;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (controller.isChoiced) return;
        inObject = true;
        targetImage.sprite = imageHover;
        targetText.color = textHover;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        inObject = false;
        ApplyNormal();
    }

    private void ApplyNormal()
    {
        targetImage.sprite = imageNormal;
        targetText.color = textNormal;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (controller.isChoiced) return;
        targetImage.GetComponent<RectTransform>().localScale = new Vector2(0.9f, 0.9f);
        targetImage.color = Color.black;
        targetText.color = textNormal;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (controller.isChoiced) return;
        if(inObject)
        {
            controller.SetAnimation(m_ChoiceValue);
            controller.isChoiced = true;
        }
        targetImage.GetComponent<RectTransform>().localScale = Vector2.one;
        targetImage.color = Color.white;
    }
}
