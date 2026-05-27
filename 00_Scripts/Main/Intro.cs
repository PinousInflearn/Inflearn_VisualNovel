using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Intro : MonoBehaviour
{
    public static Intro Instance = null;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        Time.timeScale = 1;
    }

    public Fade fade;
    [SerializeField] private Transform mainCanvas;
    [SerializeField] private TMP_Dropdown dropDown;
    [SerializeField] private GameObject SettingPopup;

    private LanguageType SelectedType = LanguageType.kr;
    private void Start()
    {
        dropDown.onValueChanged.AddListener(OnDropDownChanged);
    }

    void OnDropDownChanged(int index)
    {
        SelectedType = (LanguageType)index;
    }

    public void OnConfirmLanguage()
    {
        Localization_Mng.Instance.SetLanguage(SelectedType);
    }

    public void OnSetting()
    {
        SettingPopup.SetActive(true);
    }

    public void OnLoad()
    {
        SetSaveLoadPanel(SaveLoadType.Load);
    }

    public void OnExit()
    {
        Application.Quit();
    }

    private void SetSaveLoadPanel(SaveLoadType type)
    {
        var go = Instantiate(Resources.Load<GameObject>("UI/Save&Load"), mainCanvas);
        go.transform.SetSiblingIndex(mainCanvas.childCount - 2);
        var script = go.GetComponent<SaveLoad>();
        script.Initalize(type);
    }

    public void GameStart()
    {
        fade.FadeOut(1.0f, 1.0f , () => SceneManager.LoadScene("InGame"));
    }


}
