using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ScenarioData", menuName = "Scriptable Objects/ScenarioData")]
public class ScenarioData : ScriptableObject
{
    public string ScenarioId;
    public List<ScenarioBranch> Branches = new();
}

[Serializable]
public class ScenarioBranch
{
    public string BranchId;

    public bool Foldout = true;

    public List<ScenarioStep> Steps = new();
    public BranchEnd End = new();
}

public enum BranchEndType
{
    Wait,
    Text,
    Choice,
    TextOrTimer
}

[Serializable]
public class BranchEnd
{
    public BranchEndType Type;

    public float WaitTime;
    public List<EndDialogueLine> Lines = new();
    public List<ChoiceLine> choiceLine = new();
}

[Serializable]
public class EndDialogueLine
{
    public string Speaker;
    public string Text;
}

[Serializable] 
public class ChoiceLine
{
    public string Text;
    public string BranchText;
}