using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Localization_Image : MonoBehaviour
{
    public Sprite[] images;
    private Image m_Image;

    private void Start()
    {
        m_Image = GetComponent<Image>();
        SetKeyLocal();
    }

    private void OnEnable()
    {
        StartCoroutine(DelayLanguage());
    }

    IEnumerator DelayLanguage()
    {
        yield return new WaitForSeconds(0.1f);
        Localization_Mng.Instance.OnLanguageChanged += SetKeyLocal;
    }
    private void OnDisable()
    { 
        Localization_Mng.Instance.OnLanguageChanged -= SetKeyLocal;
    }

    private void SetKeyLocal()
    {
        m_Image.sprite = Localization_Mng.Instance.CurrentLanguage == LanguageType.kr ? images[0] : images[1];
        m_Image.SetNativeSize();
    }
}
