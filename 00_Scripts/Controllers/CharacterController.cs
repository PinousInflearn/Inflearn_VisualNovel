using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


public class CharacterController : MonoBehaviour
{
    [SerializeField] private float fadeDuration;
    [SerializeField] private GameObject exclamationMark;

    Coroutine translateCoroutine;
    Dictionary<Character, Character_Part> characters = new Dictionary<Character, Character_Part>();

    public void ClearAllCharacter()
    {
        foreach(var character in characters)
        {
            Destroy(character.Value.gameObject);
        }
        characters.Clear();
    }

    public void SetTranslateLoad(Vector2 end, Character type)
    {
        CheckCharacter(type).transform.localPosition = end;
    }

    public void Hide(Character type) => CheckCharacter(type).gameObject.SetActive(false);
    public void Show(Character type, int layer = 0, bool flip = false)
    {
        var character = CheckCharacter(type);
        character.gameObject.SetActive(true);
        
        if(layer != 0)
            character.transform.SetSiblingIndex(layer);

        character.transform.localScale = flip ? new Vector2(-1, 1) : new Vector2(1, 1); 
    }
    private Character_Part CheckCharacter(Character type)
    {
        if (!characters.ContainsKey(type))
        {
            var go = Instantiate(Resources.Load<Character_Part>("Character/" + type.ToString()), transform);
            characters.Add(type, go);
        }

        return characters[type];
    }

    public void SetAnimation(Character type, string temp, bool flipAnim = false)
    {
        Animator animator = CheckCharacter(type).animator;
        animator.ResetTrigger("IDLE");
        animator.SetTrigger(temp);

        animator.SetFloat("Reverse", flipAnim ? -1.0f : 1.0f);
    }

    public void SetExclamation(Character type)
    {
        ShowExclamation(CheckCharacter(type).transform);
    }

    void ShowExclamation(Transform parent)
    {
        var effect = Instantiate(exclamationMark);
        effect.transform.SetParent(this.transform);
        effect.GetComponent<RectTransform>().anchoredPosition = new Vector2(parent.localPosition.x, parent.localPosition.y + 100.0f);
        Destroy(effect, 1.5f);
    }

    public void SetTranslate(bool fade , Character type, Vector2 startPos, Vector2 endPos, float moveDuration = 1.0f, bool zRotate = false)
    {
        StartCoroutine(TranslateCoroutine(fade ,type, startPos, endPos, moveDuration));

        CheckCharacter(type).rectTransform.eulerAngles = new Vector3(0, 0, zRotate ? 90 : 0);
    }

    IEnumerator TranslateCoroutine(bool fade, Character type, Vector2 startPos, Vector2 endPos, float moveDuration = 1.0f)
    {
        RectTransform rect = CheckCharacter(type).rectTransform;
        if (rect.anchoredPosition != startPos && fade)
        {
            yield return StartCoroutine(FadeMovement(type, startPos));
        }
        else 
            rect.anchoredPosition = startPos;

        float t = 0f;
        float duration = moveDuration;

        Vector2 from = rect.anchoredPosition;

        while(t< 1f)
        {
            t += Time.deltaTime / duration;
            rect.anchoredPosition = Vector2.Lerp(from, endPos, t);
            yield return null;
        }

        rect.anchoredPosition = endPos;
        yield return new WaitForSeconds(0.01f);
        SetAnimation(type, "IDLE");

        yield return new WaitForSeconds(0.5f);
        CheckCharacter(type).animator.ResetTrigger("IDLE");
    }

    IEnumerator FadeMovement(Character type, Vector2 targetPos)
    {
        RectTransform rect = CheckCharacter(type).rectTransform;
        CanvasGroup group = CheckCharacter(type).canvasGroup;
        float t = 0f;
        while(t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            group.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        rect.anchoredPosition = targetPos;

        t = 0f;
        while(t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            group.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        group.alpha = 1f;
    }
}
