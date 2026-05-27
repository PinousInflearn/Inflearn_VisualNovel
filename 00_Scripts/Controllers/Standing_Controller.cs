using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Standing_Controller : MonoBehaviour
{
    [SerializeField] private GameObject Dim;
    [SerializeField] private Image[] images;
    List<StandStep> steps = new();

    public void Hide()
    {
        Dim.SetActive(false);

        for(int i = 0; i < images.Length; i++)
            images[i].gameObject.SetActive(false);
    }

    public void SetColor(string temp)
    {
        for (int i = 0; i < steps.Count; i++)
        {
            var standingtemp = Localization_Mng.Instance.Get(TableType.Speaker, steps[i].temp);
            if(temp == standingtemp)
                images[i].color = Color.white;
            else
                images[i].color = Color.gray;
        }
    }
    public void SetSprite(StandStep[] sprites)
    {
        steps.Clear();
        if (Dim.activeSelf == false)
            Dim.SetActive(true);

        if (sprites.Length == 1) images[1].gameObject.SetActive(false);

        for (int i = 0; i < sprites.Length; i++)
        {
            steps.Add(sprites[i]);
            images[i].gameObject.SetActive(true);
            images[i].color = Color.white;
            images[i].sprite = sprites[i].sprite;
            images[i].SetNativeSize();
            images[i].transform.localPosition = Vector2.zero;
        }

        if (sprites.Length > 1)
        {
            images[0].transform.localPosition = new Vector2(-350.0f, 0);
            images[1].transform.localPosition = new Vector2(350.0f, 0);
        }
    }
}
