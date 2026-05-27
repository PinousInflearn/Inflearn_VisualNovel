using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum CharacterState
{
    Animation,
    Translate,
    Hide
}
public enum EndingType
{
    None,
    BadEnding_EternalWanderer,
    BadEnding_Devoured,
    BadEnding_NewRecruit,
    BadEnding_LastStop,
    TrueEnding_WayBack
}
public enum Character
{
    Mia,
    Creature01,
    Guide,
    Dongbak,
    Mockrun,
    Creature02,
    Creature03,
    Creature04,
    Mouse,
    Dongbak_Creature,
    Mockrun_Creature,
    Rubra
}

public enum Sound
{
    BGM,
    EFFECT,
    BGMStop
}
public enum StepType
{
    Skip,
    Character,
    Fade,
    BG,
    Stand,
    End,
    SetBranch,
    HideAny,
    SetEnding,
    Video,
    EndVideo,
    Shake,
    GetItem,
    HideItem,
    Effect,
    SetBranchIndex,
    Sound,
    ChoiceAnyWay
}

[Serializable]
public class ScenarioStep
{
    public StepType Type;
    public EndingType endingType;
    public EffectType effectType;
    public Sound soundType;
    public List<CharacterStep> Characters = new();
    
    public List<StandStep> Stands = new();
    public bool isEnd;
    public bool SkipOn;
    public bool FadeIn;
    public bool HideAnyType;

    public float shakeDuration;
    public float shakeStrength;

    public int branchIndex;
    public int ItemValue;
    public int VideoValue;
    public float FadeDuration;
    public float FadeDelay;
    public string SetBranch;
    public float BG_Duration;
    public float BG_Speed;
    public bool BG_Infinity;
    public Sprite BG_m_Sprite;
    public AudioClip Sound_Effect;
}

[Serializable]
public class StandStep
{
    public Sprite sprite;
    public string temp;
}

[Serializable]
public class CharacterStep
{
    public Character CharacterType;
    public CharacterState CharacterStateType;
    public bool Fade;
    public bool CharacterFlip;
    public bool FlipAnimator;
    public bool ZRotate;
    public string Character_Animation;
    public Vector2 Character_startPos;
    public Vector2 Character_endPos;

    public float moveDuration;
    public int layer;
}
