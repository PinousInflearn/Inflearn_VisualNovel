using System;
using System.Collections;
using TMPro;
using UnityEngine;
using Random = System.Random;

public class DialogueController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject nextIndicator;

    [Header("Dialogue")]
    public string speaker;
    public string line;
    [SerializeField] private float nextDelay = 0.3f;

    [HideInInspector] public int lineIndex = -1;

    bool isTyping = false;
    bool canGoNext = false;

    Coroutine typingCoroutine;

    string currentText;

    private void Start()
    {
        nextIndicator.SetActive(false);
    }

    public void OnClick()
    {
        if(isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentText;
            isTyping = false;
            StartCoroutine(ShowNextIndicatorDelay());
            return;
        }

        if(canGoNext)
        {
            NextLine();
        }
    }

    void ShowLine(string speaker, string text)
    {
        InGame.Instance.SetColorStand(speaker);
        if(string.IsNullOrEmpty(speaker))
        {
            nameText.gameObject.SetActive(false);
        }
        else
        {
            nameText.gameObject.SetActive(true);
            nameText.text = speaker;
        }

        currentText = text;

        dialogueText.text = "";
        nextIndicator.SetActive(false);
        canGoNext = false;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        bool isTag = false;
        for (int i = 0; i < currentText.Length; i++)
        {
            char c = currentText[i];

            if (c == '<')
            {
                isTag = true;
            }
            if (!isTag)
            {
                dialogueText.text += c;
                Main_Mng.Instance.PlaySound(Resources.Load<AudioClip>($"Sound/Common_UI_Text_Type_0{UnityEngine.Random.Range(1, 7)}"));
                yield return new WaitForSeconds(Main_Mng.Instance.TextSpeed);
            }
            else
            {
                dialogueText.text += c;
            }

            if (c == '>')
            {
                isTag = false;
            }
        }

        isTyping = false;
        StartCoroutine(ShowNextIndicatorDelay());
    }

    IEnumerator ShowNextIndicatorDelay()
    {
        nextIndicator.SetActive(true);
        yield return new WaitForSeconds(nextDelay);
        canGoNext = true;
    }

    public void NextLine()
    {
        lineIndex++;

        if(lineIndex >= InGame.Instance.TextCount())
        {
            canGoNext = false;
            lineIndex = -1;
            InGame.Instance.OnBranch();
            return;
        }

        ShowLine(InGame.Instance.Speaker(lineIndex), InGame.Instance.Dialogue(lineIndex));
    }
}
