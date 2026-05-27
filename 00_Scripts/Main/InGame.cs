using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class InGame : MonoBehaviour
{
    public static InGame Instance = null;
   
    public ScenarioData m_Data;

    ScenarioBranch branch;
    
    [Header("## Controller ##")]
    [SerializeField] private DialogueController m_Controller;
    [SerializeField] private InGame_MenuBox m_MenuBox;
    [SerializeField] private CharacterController m_CharacterController;
    [SerializeField] private BG_Controller m_BGController;
    [SerializeField] private Standing_Controller m_StandingController;
    [SerializeField] private Choice_Controller m_ChoiceController;
    public GameObject m_HideController;
    [SerializeField] private EndingController m_EndingController;
    [SerializeField] private VideoController m_VideoController;
    [SerializeField] private EffectController m_EffectController;
    [SerializeField] private ItemController m_ItemController;
    public Fade fade;

    [Header("## UI")]
    [SerializeField] private Transform mainCanvas;
    [SerializeField] private GameObject Menu;
    List<GameObject> NoneCaptureSave = new();
    Dictionary<string, ScenarioBranch> branches = new Dictionary<string, ScenarioBranch>();
    public List<bool> choiceList = new List<bool>();
    bool isEnd = false;
    EndingType ending;
    bool isSetBranch;
    bool isEndVideo;
    string branchText;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }

        InitBranch();
    }

    private void Start()
    {
        if (Main_Mng.isLoadGame)
        {
            Main_Mng.isLoadGame = false;
            fade.FadeIn(1.0f, 0.0f);
            LoadBranch(Main_Mng.scenarioIndex, Main_Mng.BranchNumber);
            return;
        }
        // fade.FadeIn(1.0f, 0.0f);
        OnBranch();
    }
    private void InitBranch()
    {
        m_Data = Resources.Load<ScenarioData>($"S#{Main_Mng.scenarioIndex + 1}");
        branches.Clear();
        for (int i = 0; i < m_Data.Branches.Count; i++)
            branches.Add(m_Data.Branches[i].BranchId.Split("#")[1], m_Data.Branches[i]);
    }
    public string SaveBranch()
    {
        return $"{Main_Mng.scenarioIndex}#{branch.BranchId.Split('#')[1]}";
    }

    public void Capture(int index, Action action = null)
    {
        StartCoroutine(CaptureUI(index, action));
    }

    IEnumerator CaptureUI(int index, Action action = null)
    {
        NoneCaptureSave.Clear();
        SetNoneCaptureActive(false);

        yield return new WaitForEndOfFrame();

        Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();

        SetNoneCaptureActive(true);

        SaveCapturedImage(index, tex);

        action?.Invoke();
    }

    void SaveCapturedImage(int index, Texture2D tex)
    {
        byte[] png = tex.EncodeToPNG();

        string dir = Application.persistentDataPath + "/SaveImages";
        if (!System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);

        string path = $"{dir}/save_{index}.png";
        System.IO.File.WriteAllBytes(path, png);

        PlayerPrefs.SetString($"#{index}_ImagePath", path);
    }

    void SetNoneCaptureActive(bool active)
    {
        int layer = LayerMask.NameToLayer("NoneCapture");

        if (active == true)
        {
            foreach (var obj in NoneCaptureSave)
            {
                obj.SetActive(true);
            }

            NoneCaptureSave.Clear();
        }
        else if (active == false)
        {
            foreach (Transform T in mainCanvas.GetComponentsInChildren<Transform>())
            {
                if (T.gameObject.layer == layer)
                {
                    NoneCaptureSave.Add(T.gameObject);
                    T.gameObject.SetActive(false);
                }
            }
        }
    }
    public void OnExit()
    {
        Application.Quit();
    }

    public void OnTitle()
    {
        SceneManager.LoadScene("Intro");
    }

    public void OnMenu(bool isActive)
    {
        Time.timeScale = isActive ? 0.0f : 1.0f;
        Menu.SetActive(isActive);
    }
    public void OnSave()
    {
        SetSaveLoadPanel(SaveLoadType.Save);
    }

    public void OnLoad()
    {
        SetSaveLoadPanel(SaveLoadType.Load);
    }

    private void SetSaveLoadPanel(SaveLoadType type)
    {
        var go = Instantiate(Resources.Load<GameObject>("UI/Save&Load"), mainCanvas);
        go.transform.SetSiblingIndex(mainCanvas.childCount - 2);
        var script = go.GetComponent<SaveLoad>();
        script.Initalize(type);
    }

    public void OnSkip()
    {
        int nowBranch = Main_Mng.branchIndex;
        int value = 0;

        foreach (var branch in branches)
        {
            value++;
            if (value > nowBranch)
            {
                for (int i = 0; i < branch.Value.Steps.Count; i++)
                {
                    if (branch.Value.Steps[i].Type == StepType.Skip)
                    {
                        if (!branch.Value.Steps[i].SkipOn)
                        {
                            Main_Mng.branchIndex = value - 1;
                            fade.FadeOut(1.0f, 0.5f, () =>
                            {
                                OnBranch();
                                fade.FadeIn(1.0f, 0.0f);
                            });
                            return;
                        }
                    }
                }
            }
        }
    }


    public void LoadBranch(int scenarioNumber, string branchNumber)
    {
        Main_Mng.scenarioIndex = scenarioNumber;
        InitBranch();
        m_StandingController.Hide();
        branch = branches[branchNumber];

        Dictionary<Character, CharacterStep> characters = new Dictionary<Character, CharacterStep>();
        Sprite bg_Sprite = null;
        bool skipOn = false;
        bool hideOn = false;
        foreach(var stepBranch in branches)
        {
            for(int i = 0; i < stepBranch.Value.Steps.Count; i++)
            {
                switch(stepBranch.Value.Steps[i].Type)
                {
                    case StepType.Character:
                        for (int j = 0; j < stepBranch.Value.Steps[i].Characters.Count; j++)
                        {
                            var character = stepBranch.Value.Steps[i].Characters[j];
                            if(!characters.ContainsKey(character.CharacterType))
                                characters.Add(character.CharacterType, character);
                            else
                                characters[character.CharacterType] = character;

                            if(character.CharacterStateType == CharacterState.Hide)
                                characters.Remove(character.CharacterType);
                        }
                        break;
                    case StepType.BG:
                        bg_Sprite = stepBranch.Value.Steps[i].BG_m_Sprite;
                        break;
                    case StepType.Skip:
                        skipOn = stepBranch.Value.Steps[i].SkipOn;
                        break;
                    case StepType.HideAny:
                        hideOn = stepBranch.Value.Steps[i].HideAnyType;
                        break;
                }
            }
        }

        m_CharacterController.ClearAllCharacter();
        foreach(var character in characters)
        {
            m_CharacterController.Show(character.Key);
            m_CharacterController.SetAnimation(character.Key,character.Value.Character_Animation);
            m_CharacterController.SetTranslateLoad(character.Value.Character_endPos, character.Key);
        }
        m_BGController.ChangeBackGround(bg_Sprite);
        m_MenuBox.SkipEnabled(skipOn);
        m_HideController.SetActive(hideOn);
        SetStep();
    }

    public void OnBranch(bool Choices = false, string choiceValue = "")
    {
        if (Main_Mng.branchIndex == 158)
        {
            SceneManager.LoadScene("Intro");
            return;
        }
        if(ending != EndingType.None)
        {
            m_EndingController.gameObject.SetActive(true);
            m_EndingController.SetEnding(ending);
            return;
        }
        if (isEnd)
        {
            isEnd = false;
            Main_Mng.branchIndex = 0;
            Main_Mng.scenarioIndex++;
            InitBranch();
            fade.FadeOut(1.0f, 1.0f, () =>
            {
                m_CharacterController.ClearAllCharacter();
                OnBranch();
            });
            return;
        }

        if(isSetBranch)
        {
            isSetBranch = false;
            Choices = true;
            choiceValue = branchText;
        }

        Main_Mng.branchIndex++;
        if (Choices)
            branch = branches[choiceValue];
        else
            branch = branches[Main_Mng.branchIndex.ToString()];

        branchText = "";
        SetStep();
    }

    private void SetStep()
    {
        bool isHideStand = true;
        if (branch.Steps.Count > 0)
        {
            for (int i = 0; i < branch.Steps.Count; i++)
            {
                switch (branch.Steps[i].Type)
                {
                    case StepType.Skip:
                        m_MenuBox.SkipEnabled(branch.Steps[i].SkipOn);
                        break;
                    case StepType.Character:
                        for (int j = 0; j < branch.Steps[i].Characters.Count; j++)
                        {
                            var character = branch.Steps[i].Characters[j];

                            m_CharacterController.Show(character.CharacterType, character.layer, character.CharacterFlip);

                            if (character.CharacterStateType == CharacterState.Hide)
                            {
                                m_CharacterController.Hide(character.CharacterType);
                                continue;
                            }

                            if (character.CharacterStateType == CharacterState.Animation)
                            {
                                if (character.Character_Animation == "Effect")
                                    m_CharacterController.SetExclamation(character.CharacterType);
                                else
                                    m_CharacterController.SetAnimation(character.CharacterType, character.Character_Animation, character.FlipAnimator);
                            }
                            if (character.CharacterStateType == CharacterState.Translate)
                                m_CharacterController.SetTranslate(
                                    character.Fade,
                                    character.CharacterType,
                                    character.Character_startPos,
                                    character.Character_endPos,
                                    character.moveDuration,
                                    character.ZRotate);
                        }
                        break;
                    case StepType.BG:
                        if (branch.Steps[i].BG_Duration == 0 && branch.Steps[i].BG_Infinity == false && branch.Steps[i].BG_m_Sprite == null)
                            m_BGController.StopSteps();
                        if (branch.Steps[i].BG_Duration > 0)
                            m_BGController.PlayScroll(branch.Steps[i].BG_Duration, 3840.0f * 2,
                                branch.Steps[i].BG_Infinity);
                        if (branch.Steps[i].BG_m_Sprite != null)
                            m_BGController.ChangeBackGround(branch.Steps[i].BG_m_Sprite);
                        break;
                    case StepType.Stand:
                        isHideStand = false;
                        m_StandingController.SetSprite(branch.Steps[i].Stands.ToArray());
                        break;
                    case StepType.Fade:
                        if (branch.Steps[i].FadeIn)
                            fade.FadeIn(branch.Steps[i].FadeDuration, branch.Steps[i].FadeDelay);
                        else fade.FadeOut(branch.Steps[i].FadeDuration, branch.Steps[i].FadeDelay);
                        break;
                    case StepType.End:
                        if (branch.Steps[i].isEnd)
                            isEnd = true;
                        break;
                    case StepType.SetBranch:
                        if (!string.IsNullOrEmpty(branch.Steps[i].SetBranch))
                        {
                            isSetBranch = true;
                            branchText = branch.Steps[i].SetBranch;
                        }
                        break;
                    case StepType.HideAny:
                        m_HideController.SetActive(branch.Steps[i].HideAnyType);
                        break;
                    case StepType.SetEnding:
                        ending = branch.Steps[i].endingType;
                        break;
                    case StepType.Video:
                        m_VideoController.SetVideo(branch.Steps[i].VideoValue);
                        break;
                    case StepType.EndVideo:
                        m_VideoController.CheckOver();
                        break;
                    case StepType.Shake:
                        m_EffectController.Shake(branch.Steps[i].shakeDuration, branch.Steps[i].shakeStrength);
                        break;
                    case StepType.GetItem:
                        m_ItemController.GetItem(branch.Steps[i].ItemValue);
                        break;
                    case StepType.HideItem:
                        m_ItemController.Hide();
                        break;
                    case StepType.Effect:
                        if (branch.Steps[i].effectType == EffectType.Hide)
                            m_EffectController.HideEffect();
                        else
                            m_EffectController.SetEnumEffect(branch.Steps[i].effectType);
                        break;
                    case StepType.SetBranchIndex:
                        Main_Mng.branchIndex = branch.Steps[i].branchIndex;
                        break;
                    case StepType.Sound:
                        switch (branch.Steps[i].soundType)
                        {
                            case Sound.BGM:
                                Main_Mng.Instance.ChangeBGM(branch.Steps[i].Sound_Effect);
                                break;
                            case Sound.EFFECT:
                                Main_Mng.Instance.PlaySound(branch.Steps[i].Sound_Effect);
                                break;
                            default:
                                Main_Mng.Instance.StopSound();
                                break;
                        }
                        break;
                    case StepType.ChoiceAnyWay:
                        if (choiceList.Count == 0)
                        {
                            for(int j = 0 ; j < branch.End.choiceLine.Count; j++)
                                choiceList.Add(false);
                        }
                        break; 
                }
            }

          
        }
        if (isHideStand)
        {
            m_StandingController.Hide();
        }
        switch (branch.End.Type)
        {
            case BranchEndType.Text:
                m_ChoiceController.gameObject.SetActive(false);
                m_Controller.gameObject.SetActive(true);
                m_Controller.lineIndex = -1;
                m_Controller.NextLine();
                break;
            case BranchEndType.Wait:
                m_ChoiceController.gameObject.SetActive(false);
                m_Controller.gameObject.SetActive(false);
                StartCoroutine(WaitDelayCoroutine(branch.End.WaitTime));
                break;
            case BranchEndType.Choice:
                m_ChoiceController.gameObject.SetActive(true);
                m_ChoiceController.SetChoicePanel(branch.End.choiceLine.ToArray());
                break;
            case BranchEndType.TextOrTimer:
                m_ChoiceController.gameObject.SetActive(false);
                m_Controller.gameObject.SetActive(true);
                m_Controller.lineIndex = -1;
                m_Controller.NextLine();
                StartCoroutine(WaitDelayCoroutine(branch.End.WaitTime));
                break;
        }
    }

    public void SetColorStand(string temp)
    {
        m_StandingController.SetColor(temp);
    }
    public int TextCount()
    {
        return branch.End.Lines.Count;
    }
    public string Choice(int index)
    {
        return Localization_Mng.Instance.Get(TableType.Choice, branch.End.choiceLine[index].Text);
    }
    public string Speaker(int index)
    {
        if(string.IsNullOrEmpty(branch.End.Lines[index].Speaker))
            return "";

        return Localization_Mng.Instance.Get(TableType.Speaker, branch.End.Lines[index].Speaker);
    }

    public string Dialogue(int index)
    {
        string temp = "";
        temp = m_Data.ScenarioId + "_" + branch.End.Lines[index].Text;
        var localTemp = Localization_Mng.Instance.Get(TableType.Dialogue, temp);
        return localTemp;
    }

    IEnumerator WaitDelayCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        OnBranch();
    }
}
