using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BG_Controller : MonoBehaviour
{
    [SerializeField] private RectTransform[] backGrounds;
    [SerializeField] private float imageWidth = 1920.0f;

    Coroutine currentCoroutine;

    private void Start()
    {
        ResetPosition();
    }

    public void ChangeBackGround(Sprite sprite)
    {
        for (int i = 0; i < backGrounds.Length; i++)
            backGrounds[i].GetComponent<Image>().sprite = sprite;
    }

    public void StopSteps()
    {
        StopAllCoroutines();
    }

    public void PlayScroll(float duration, float moveDistance, bool Infinity)
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(ScrollCoroutine(duration, moveDistance, Infinity));
    }

    IEnumerator ScrollCoroutine(float duration, float moveDistance, bool Infinity)
    {
        float t = 0f;

        while(t < duration)
        {
            float delta = (moveDistance / duration) * Time.deltaTime;

            foreach(var bg in backGrounds)
            {
                bg.anchoredPosition += Vector2.right * delta;

                if(bg.anchoredPosition.x >= imageWidth)
                {
                    bg.anchoredPosition += Vector2.left * imageWidth * backGrounds.Length;
                }
            }

            t += Time.deltaTime;
            if(Infinity)
            {
                if(t >= (duration / 2))
                {
                    t = 0;
                }
            }
            yield return null;
        }

        ResetPosition();
    }

    void ResetPosition()
    {
        for(int i = 0; i < backGrounds.Length; i++)
        {
            backGrounds[i].anchoredPosition = new Vector2(-imageWidth * i, 0.0f);
        }
    }
}
