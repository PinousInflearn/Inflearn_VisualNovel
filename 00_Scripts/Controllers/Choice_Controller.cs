using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;
using System.Collections;

public class Choice_Controller : MonoBehaviour
{
    public readonly int verticalSpacing02 = 400;
    public readonly int verticalSpacing03 = 300;
    public readonly int verticalSpacing04 = 250;

    public bool isChoiced = false;
    [SerializeField] private VerticalLayoutGroup m_Vertical;
    [SerializeField] private GameObject m_ChoiceObj;

    List<ChoiceColorChanger> choicesList = new List<ChoiceColorChanger>();
    public void SetChoicePanel(ChoiceLine[] choices)
    {
        choicesList.Clear();
        isChoiced = false;
        int paddingCount = 0;
        for(int i = 0; i < choices.Length; i++)
        {
            var go = Instantiate(m_ChoiceObj, m_Vertical.transform);
            go.gameObject.SetActive(true);
            ChoiceColorChanger changer = go.GetComponent<ChoiceColorChanger>();
            choicesList.Add(changer);

            if (InGame.Instance.choiceList.Count != 0)
            {
                if (InGame.Instance.choiceList[i] == true)
                {
                    go.gameObject.SetActive(false);
                    continue;
                }
            }
            paddingCount++;
            changer.m_ChoiceTemp = choices[i].BranchText;
            changer.SetValue((i + 1), this);
            go.GetComponentInChildren<TMP_Text>().text = InGame.Instance.Choice(i);
        }
        SetPadding(paddingCount);
    }

    public void SetAnimation(int value)
    {
        string temp = choicesList[value-1].m_ChoiceTemp;
        for(int i = 0; i < choicesList.Count; i++)
        {
            if (value == i + 1)
            {
                choicesList[i].SetAnimation(true);
            }
            else choicesList[i].SetAnimation(false);
        }

        StartCoroutine(DelayNextBranch(temp));
        
        if (InGame.Instance.choiceList.Count != 0)
        {
            InGame.Instance.choiceList[value-1] = true;
            bool noneDestroy = true;
            for (int i = 0; i < InGame.Instance.choiceList.Count; i++)
            {
                if (InGame.Instance.choiceList[i] == false) noneDestroy = false;
            }

            if (noneDestroy) InGame.Instance.choiceList.Clear();
        }
    }

    IEnumerator DelayNextBranch(string temp)
    {
        yield return new WaitForSeconds(1.0f);
        
        for(int i = 0; i < choicesList.Count; i++)
            Destroy(choicesList[i].gameObject);
        
        InGame.Instance.OnBranch(true, temp);
    }

    private void SetPadding(int value)
    {
        switch (value)
        {
            case 2:
                m_Vertical.padding.top = verticalSpacing02;
                m_Vertical.padding.bottom = verticalSpacing02;
                break;
            case 3:
                m_Vertical.padding.top = verticalSpacing03;
                m_Vertical.padding.top = verticalSpacing03;
                break;
            case 4:
                m_Vertical.padding.top = verticalSpacing04;
                m_Vertical.padding.top = verticalSpacing04;
                break;
        }
    }
}
