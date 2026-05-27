using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingPopUp : MonoBehaviour
{
    [SerializeField] private Image[] TextType;
    [SerializeField] private Image[] GraphicType;

    [SerializeField] private Slider Bgm_Slider;
    [SerializeField] private Slider SFX_Slider;

    [SerializeField] private TextMeshProUGUI TextText;
    [SerializeField] private TextMeshProUGUI GraphicText;
    [SerializeField] private TextMeshProUGUI BGMText;
    [SerializeField] private TextMeshProUGUI SFXText;
    private int baseWidth = 1920;
    private int baseHeight = 1080;
    private int textValue, graphicValue;
    private void Start()
    {
        int TextValue = PlayerPrefs.GetInt("TextValue", 1);
        int GraphicValue = PlayerPrefs.GetInt("GraphicValue", 0);

        textValue = TextValue;
        graphicValue = GraphicValue;

        CheckTextValue(textValue);
        CheckGraphicValue(graphicValue);
        
        GetBGMValue();
        GetSFXValue();

        Bgm_Slider.onValueChanged.AddListener(OnSliderChangeBGM);
        SFX_Slider.onValueChanged.AddListener(OnSliderChangeSFX);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameObject.SetActive(false);
        }
    }

    public void OnSliderChangeSFX(float value)
    {
        Main_Mng.Instance.SetSFXAudio(value);
        GetSFXValue();
    }
    public void OnSliderChangeBGM(float value)
    {
        Main_Mng.Instance.SetBGMAudio(value);
        GetBGMValue();
    }

    public void GetBGMValue()
    {
        Bgm_Slider.value = Main_Mng.Instance.bgmValue;
        BGMText.text = (Mathf.FloorToInt(Main_Mng.Instance.bgmValue * 100.0f)).ToString();
    }

    public void GetSFXValue()
    {
        SFX_Slider.value = Main_Mng.Instance.sfxValue;
        SFXText.text = (Mathf.FloorToInt(Main_Mng.Instance.sfxValue * 100.0f)).ToString();
    }

    private void CheckTextValue(int value)
    {
        PlayerPrefs.SetInt("TextValue", value);
        for (int i = 0; i < TextType.Length; i++)
        {
            if (i == value)
                TextType[i].color = Color.red;
            else TextType[i].color = Color.white;
        }
        switch (value)
        {
            case 0: 
                TextText.text = Localization_Mng.Instance.Get(TableType.UI,"Slow");
                Main_Mng.Instance.TextSpeed = 0.08f;
                break;
            case 1: 
                TextText.text = Localization_Mng.Instance.Get(TableType.UI,"Normal");
                Main_Mng.Instance.TextSpeed = 0.04f;
                break;
            case 2: 
                TextText.text = Localization_Mng.Instance.Get(TableType.UI,"Fast");
                Main_Mng.Instance.TextSpeed = 0.02f;
                break;
        }
    }

    private void CheckGraphicValue(int value)
    {
        PlayerPrefs.SetInt("GraphicValue", value);

        for (int i = 0; i < GraphicType.Length; i++)
        {
            GraphicType[i].color = (i == value) ? Color.red : Color.white;
        }

        switch (value)
        {
            case 0:
                GraphicText.text = Localization_Mng.Instance.Get(TableType.UI, "FullScreen");

                Screen.SetResolution(baseWidth, baseHeight, true);
                break;

            case 1:
                GraphicText.text = Localization_Mng.Instance.Get(TableType.UI, "Windowed");

                Screen.SetResolution(baseWidth / 2, baseHeight / 2, false);
                break;
        }
    }

    public void SetTextValue(int value)
    {
        textValue += value;
        if (textValue < 0) textValue = 2;
        else if (textValue > 2) textValue = 0;
        CheckTextValue(textValue);
    }

    public void SetGraphicValue(int value)
    {
        graphicValue += value;
        if (graphicValue < 0) graphicValue = 1;
        else if (graphicValue > 1) graphicValue = 0;
        CheckGraphicValue(graphicValue);
    }
}
