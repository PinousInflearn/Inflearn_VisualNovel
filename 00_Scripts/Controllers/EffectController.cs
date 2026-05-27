using System.Collections;
using TMPro;
using UnityEngine;

public enum EffectType
{
    Hide,
    Effect00,
    Effect01,
    Effect02,
    Effect03,
    Effect04,
    Effect05,
    M_Ending
}
public class EffectController : MonoBehaviour
{
    RectTransform rect;
    Vector2 originPos;
    Coroutine shakeCoroutine;

    [SerializeField] private GameObject Effect00Type;
    [SerializeField] private GameObject Effect01Type;
    [SerializeField] private GameObject Effect02Type;
    [SerializeField] private GameObject Effect03Type;
    [SerializeField] private GameObject Effect04Type;
    [SerializeField] private GameObject Effect05Type;

    [SerializeField] private GameObject M_EndingEffect;

    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] float startInterval = 0.05f;  
    [SerializeField] float minInterval = 0.008f;   
    [SerializeField] float accelerateSpeed = 0.97f;
    [SerializeField] float scrollSpeed = 80f;
    char[] glitchChars = new char[]
    {
          '#', '@', '%', '&', '*', '!', '?', '/', '\\',
          '█', '▓', '▒', '░'
    };
    Coroutine textGlitchCoroutine;
    void Awake()
    {
        rect = GetComponent<RectTransform>();
        originPos = rect.anchoredPosition;
    }
    public void Shake(float duration, float strength)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, strength));
    }

    public void SetEnumEffect(EffectType type)
    {
        switch(type)
        {
            case EffectType.Effect00:
                Effect00Type.gameObject.SetActive(true);
                break;
            case EffectType.Effect01:
                Effect01Type.gameObject.SetActive(true);
                StartCoroutine(TypeLine());
                break;
            case EffectType.Effect02:
                Effect02Type.gameObject.SetActive(true);
                break;
            case EffectType.Effect03:
                Effect03Type.gameObject.SetActive(true);
                break;
            case EffectType.Effect04:
                Effect04Type.gameObject.SetActive(true);
                var effectText = Effect04Type.transform.GetComponentInChildren<TMP_Text>();
                effectText.text = Localization_Mng.Instance.Get(TableType.Dialogue, "S#6_Creature04");
                break;
            case EffectType.Effect05:
                Effect05Type.gameObject.SetActive(true);
                var effectText05 = Effect05Type.transform.GetComponentInChildren<TMP_Text>();
                effectText05.text = Localization_Mng.Instance.Get(TableType.Dialogue, "S#6_B23");
                break;
            case EffectType.M_Ending:
                M_EndingEffect.SetActive(true);
                break;
        }
    }

    public void HideEffect()
    {
        StopAllCoroutines();
        Effect00Type.gameObject.SetActive(false);
        Effect01Type.gameObject.SetActive(false);
        Effect02Type.gameObject.SetActive(false);
        Effect03Type.gameObject.SetActive(false);
        Effect04Type.gameObject.SetActive(false);
        Effect05Type.gameObject.SetActive(false);
        M_EndingEffect.SetActive(false);
    }

    IEnumerator TypeLine()
    {
        dialogueText.text = "";
        dialogueText.color = new Color(0.9f, 0.05f, 0.05f);
        dialogueText.enableWordWrapping = false;

        string t1 = Localization_Mng.Instance.Get(TableType.Dialogue, "S#4_Creature05");
        string t2 = Localization_Mng.Instance.Get(TableType.Dialogue, "S#4_Creature06");

        yield return StartCoroutine(TypeText(t1, 0.05f, 0.02f));
        yield return StartCoroutine(TypeText(t2, 0.04f, 0.015f));

        yield return StartCoroutine(RepeatOverflow(t1, t2, 15));
        StartTextGlitch();
    }

    IEnumerator TypeText(string text, float startDelay, float endDelay)
    {
        int length = text.Length;

        for (int i = 0; i < length; i++)
        {
            dialogueText.text += text[i];

            float t = (float)i / length;
            float delay = Mathf.Lerp(startDelay, endDelay, t * t); 

            yield return new WaitForSeconds(delay);
        }

        dialogueText.text += "\n";
    }

    IEnumerator RepeatOverflow(string t1, string t2, int repeatCount)
    {
        for (int i = 0; i < repeatCount; i++)
        {
            dialogueText.text += t1 + "\n";
            dialogueText.text += t2 + "\n";

            yield return new WaitForSeconds(0.05f);
        }
    }
    void StartTextGlitch()
    {
        if (textGlitchCoroutine != null)
            StopCoroutine(textGlitchCoroutine);

        textGlitchCoroutine = StartCoroutine(TextGlitchLoop());
    }
    IEnumerator TextGlitchLoop()
    {
        while (true)
        {
            string original = dialogueText.text;
            if (string.IsNullOrEmpty(original))
            {
                yield return null;
                continue;
            }

            char[] chars = original.ToCharArray();

            int glitchCount = Mathf.Max(1, chars.Length / 30);

            for (int i = 0; i < glitchCount; i++)
            {
                int index = Random.Range(0, chars.Length);

                if (chars[index] == '\n')
                    continue;

                chars[index] = glitchChars[Random.Range(0, glitchChars.Length)];
            }

            dialogueText.text = new string(chars);

            yield return new WaitForSeconds(0.05f);

            dialogueText.text = original;

            yield return new WaitForSeconds(Random.Range(0.05f, 0.15f));
        }
    }
    IEnumerator ShakeRoutine(float duration, float strength)
    {
        float time = 0f;

        while (time < duration)
        {
            Vector2 offset = Random.insideUnitCircle * strength;
            rect.anchoredPosition = originPos + offset;

            time += Time.unscaledDeltaTime; 
            yield return null;
        }

        rect.anchoredPosition = originPos;
        shakeCoroutine = null;
    }
}
