using System.Collections;
using UnityEngine;

public class Main_Mng : MonoBehaviour
{
    public static Main_Mng Instance = null;
    public static int scenarioIndex = 0;
    public static int branchIndex = 0;
    public static string BranchNumber = "";
    public static bool isLoadGame = false;
    public float TextSpeed = 0.04f;

    private AudioSource BGM;
    private AudioSource SFX;

    public float bgmValue;
    public float sfxValue;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(this.gameObject);
            
        }
        else
            Destroy(this.gameObject);

        bgmValue = PlayerPrefs.GetFloat("BGM", 1);
        sfxValue = PlayerPrefs.GetFloat("SFX", 1);

        BGM = transform.Find("BGM").GetComponent<AudioSource>();
        SFX = transform.Find("SFX").GetComponent<AudioSource>();
        
        SetBGMAudio(bgmValue);
        SetSFXAudio(sfxValue);
    }

    public void SetBGMAudio(float value)
    {
        bgmValue = value;
        BGM.volume = bgmValue;
        PlayerPrefs.SetFloat("BGM", value);
    }

    public void SetSFXAudio(float value)
    {
        sfxValue = value;
        SFX.volume = value;
        PlayerPrefs.SetFloat("SFX", value);
    }

    public void SetLoadGame(int scenarioNumber, string branchNumber)
    {
        isLoadGame = true;
        scenarioIndex = scenarioNumber;
        BranchNumber = branchNumber;
        Intro.Instance.GameStart();
    }

    public void StopSound() => BGM.Stop();
    public void ChangeBGM(AudioClip clip)
    {
        BGM.clip = clip;
        BGM.Play();
        StartCoroutine(SmoothSound());
    }

    IEnumerator SmoothSound()
    {
        float current = 0.0f;
        float percent = 0.0f;
        float start = 0.0f;
        float end = 1.0f;
        while (percent < 1.0f)
        {
            current += Time.deltaTime;
            percent = current / 3.0f;
            float MathLerp = Mathf.Lerp(start, end, percent);
            BGM.volume = MathLerp;
            yield return null;
        }
    }
    public void PlaySound(AudioClip clip)
    {
        SFX.PlayOneShot(clip);
    }
}
