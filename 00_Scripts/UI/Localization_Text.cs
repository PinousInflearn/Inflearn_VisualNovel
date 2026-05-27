using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Localization_Text : MonoBehaviour
{
    public string key;
    public bool Reverse = false;
    private TextMeshProUGUI m_Text;

    private void Start()
    {
        m_Text = GetComponent<TextMeshProUGUI>();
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
        if (Reverse)
        {
            m_Text.text = Localization_Mng.Instance.ReverseGet(TableType.UI, key);
        }
        else
        {
            m_Text.text = Localization_Mng.Instance.Get(TableType.UI, key);
        }
    }
}
