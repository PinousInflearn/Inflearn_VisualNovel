using UnityEngine;
using UnityEditor;
using System;
using Codice.CM.Common;
using UnityEngine.TextCore.Text;
using Unity.VisualScripting;
using UnityEngine.Rendering;

[CustomEditor(typeof(ScenarioData))]
public class ScenarioEditor : Editor
{
    GUIStyle stepsStyle;
    GUIStyle endStyle;

    void InitStyles()
    {
        stepsStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            normal =
            {
                textColor = new Color(0.3f, 0.7f, 1f)
            }
        };

        endStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            normal =
            {
                textColor = new Color(1f, 0.45f, 0.45f)
            }
        };
    }

    public override void OnInspectorGUI()
    {
        InitStyles();

        ScenarioData data = (ScenarioData)target;

        data.ScenarioId = EditorGUILayout.TextField("ID", data.ScenarioId);

        for (int i = 0; i < data.Branches.Count; i++)
        {
            ScenarioBranch branch = data.Branches[i];

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();

            branch.Foldout = EditorGUILayout.Foldout(branch.Foldout, $"{branch.BranchId}", true);

            if (GUILayout.Button("▲", GUILayout.Width(30)) && i > 0)
            {
                Swap(data.Branches, i, i - 1);
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("▼", GUILayout.Width(30)) && i < data.Branches.Count - 1)
            {
                Swap(data.Branches, i, i + 1);
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Remove", GUILayout.Width(80)))
            {
                data.Branches.RemoveAt(i);
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.EndHorizontal();

            if (branch.Foldout)
            {
                branch.BranchId = EditorGUILayout.TextField("Branch ID", branch.BranchId);

                DrawCenterLabel("STPES", stepsStyle);
                DrawSteps(branch, data);

                DrawCenterLabel("END", endStyle);
                DrawEnd(branch, data);
            }

            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("+ Add Branch"))
        {
            data.Branches.Add(new ScenarioBranch());
            EditorUtility.SetDirty(data);
            GUIUtility.ExitGUI();
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(data);
        }
    }

    void DrawSteps(ScenarioBranch branch, ScenarioData data)
    {
        for (int i = 0; i < branch.Steps.Count; i++)
        {
            ScenarioStep step = branch.Steps[i];

            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"{step.Type}", EditorStyles.boldLabel);

            if (GUILayout.Button("▲", GUILayout.Width(30)) && i > 0)
            {
                Swap(branch.Steps, i, i - 1);
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("▼", GUILayout.Width(30)) && i < branch.Steps.Count - 1)
            {
                Swap(branch.Steps, i, i + 1);
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button("Remove", GUILayout.Width(80)))
            {
                branch.Steps.RemoveAt(i);
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.EndHorizontal();

            switch (step.Type)
            {
                case StepType.Skip:
                    step.SkipOn = EditorGUILayout.Toggle("Skip On/Off", step.SkipOn);
                    break;

                case StepType.Fade:
                    step.FadeIn = EditorGUILayout.Toggle("Fade In/Out", step.FadeIn);
                    step.FadeDuration = EditorGUILayout.FloatField("Duration", step.FadeDuration);
                    step.FadeDelay = EditorGUILayout.FloatField("Delay", step.FadeDelay);
                    break;

                case StepType.Character:
                    for (int j = 0; j < step.Characters.Count; j++)
                    {
                        var character = step.Characters[j];

                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.LabelField(character.CharacterType.ToString(), EditorStyles.boldLabel);

                        if (GUILayout.Button("Remove", GUILayout.Width(80)))
                        {
                            step.Characters.RemoveAt(j);
                            EditorUtility.SetDirty(data);
                            GUIUtility.ExitGUI();
                        }

                        EditorGUILayout.EndHorizontal();

                        character.CharacterStateType =
                            (CharacterState)EditorGUILayout.EnumPopup("Character Step", character.CharacterStateType);

                        if (character.CharacterStateType == CharacterState.Animation)
                        {
                            character.Character_Animation =
                                EditorGUILayout.TextField("Animation Clip", character.Character_Animation);
                            character.CharacterFlip = EditorGUILayout.Toggle("Flip", character.CharacterFlip);
                        }
                        else if (character.CharacterStateType == CharacterState.Translate)
                        {
                            character.Character_startPos =
                                EditorGUILayout.Vector2Field("START", character.Character_startPos);
                            character.Character_endPos =
                                EditorGUILayout.Vector2Field("END", character.Character_endPos);
                            character.moveDuration = EditorGUILayout.FloatField("Duration", character.moveDuration);
                            character.Fade = EditorGUILayout.Toggle("FadeOn/Off", character.Fade);
                            character.ZRotate = EditorGUILayout.Toggle("Z_Rotate", character.ZRotate);
                        }

                        character.layer = EditorGUILayout.IntField("Layer", character.layer);
                        character.FlipAnimator = EditorGUILayout.Toggle("FlipAnimator", character.FlipAnimator);
                    }

                    if (GUILayout.Button("+ Add Character"))
                    {
                        ShowAddCharacterMenu(step, data);
                    }
                    break;

                case StepType.BG:
                    step.BG_Duration = EditorGUILayout.FloatField("Duration", step.BG_Duration);
                    step.BG_Speed = EditorGUILayout.FloatField("Speed", step.BG_Speed);
                    step.BG_m_Sprite = (Sprite)EditorGUILayout.ObjectField(
                        "Sprite",
                        step.BG_m_Sprite, typeof(Sprite), false);
                    step.BG_Infinity = EditorGUILayout.Toggle("Infinity", step.BG_Infinity);
                    break;

                case StepType.Stand:
                    for (int j = 0; j < step.Stands.Count; j++)
                    {
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.LabelField($"SPRITE/{j}", EditorStyles.boldLabel);

                        if (GUILayout.Button("Remove", GUILayout.Width(80)))
                        {
                            step.Stands.RemoveAt(j);
                            EditorUtility.SetDirty(data);
                            GUIUtility.ExitGUI();
                        }

                        EditorGUILayout.EndHorizontal();

                        step.Stands[j].sprite = (Sprite)EditorGUILayout.ObjectField(
                            $"Sprite/{j}",
                            step.Stands[j].sprite, typeof(Sprite), false);
                        step.Stands[j].temp = EditorGUILayout.TextField("StandName", step.Stands[j].temp);
                    }

                    if (GUILayout.Button("+ Add Stand Sprite"))
                    {
                        step.Stands.Add(null);
                        EditorUtility.SetDirty(data);
                    }
                    break;

                case StepType.End:
                    step.isEnd = EditorGUILayout.Toggle("End On/Off", step.isEnd);
                    break;

                case StepType.SetBranch:
                    step.SetBranch = EditorGUILayout.TextField("Branch Set", step.SetBranch);
                    break;

                case StepType.HideAny:
                    step.HideAnyType = EditorGUILayout.Toggle("Hide", step.HideAnyType);
                    break;

                case StepType.SetEnding:
                    step.endingType = (EndingType)EditorGUILayout.EnumPopup("Ending Type", step.endingType);
                    break;

                case StepType.Video:
                    step.VideoValue = EditorGUILayout.IntField("Video Value", step.VideoValue);
                    break;

                case StepType.Shake:
                    step.shakeDuration = EditorGUILayout.FloatField("Shake Duration", step.shakeDuration);
                    step.shakeStrength = EditorGUILayout.FloatField("Shake Strength", step.shakeStrength);
                    break;

                case StepType.GetItem:
                    step.ItemValue = EditorGUILayout.IntField("Item Value", step.ItemValue);
                    break;

                case StepType.Effect:
                    step.effectType = (EffectType)EditorGUILayout.EnumPopup("Effect Type", step.effectType);
                    break;

                case StepType.SetBranchIndex:
                    step.branchIndex = EditorGUILayout.IntField("Branch Index", step.branchIndex);
                    break;
                case StepType.Sound:
                    step.soundType = (Sound)EditorGUILayout.EnumPopup("Sound Effect Type", step.soundType);
                    step.Sound_Effect = (AudioClip)EditorGUILayout.ObjectField("Sound", step.Sound_Effect, typeof(AudioClip), false);
                    break;
            }

            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("+ Add Step"))
        {
            ShowAddStepMenu(branch, data);
        }
    }

    void ShowAddCharacterMenu(ScenarioStep step, ScenarioData data)
    {
        GenericMenu menu = new GenericMenu();

        foreach (Character type in Enum.GetValues(typeof(Character)))
        {
            menu.AddItem(new GUIContent(type.ToString()),
                false,
                () =>
                {
                    step.Characters.Add(new CharacterStep { CharacterType = type });
                    EditorUtility.SetDirty(data);
                });
        }

        menu.ShowAsContext();
    }

    void ShowAddStepMenu(ScenarioBranch branch, ScenarioData data)
    {
        GenericMenu menu = new GenericMenu();

        foreach (StepType type in Enum.GetValues(typeof(StepType)))
        {
            menu.AddItem(
                new GUIContent(type.ToString()),
                false,
                () =>
                {
                    branch.Steps.Add(new ScenarioStep { Type = type });
                    EditorUtility.SetDirty(data);
                }
            );
        }

        menu.ShowAsContext();
    }

    void DrawEnd(ScenarioBranch branch, ScenarioData data)
    {
        branch.End.Type = (BranchEndType)EditorGUILayout.EnumPopup("End Type", branch.End.Type);

        if (branch.End.Type == BranchEndType.Wait)
        {
            branch.End.WaitTime = EditorGUILayout.FloatField("Wait Seconds", branch.End.WaitTime);
        }
        else if (branch.End.Type == BranchEndType.Text)
        {
            for (int i = 0; i < branch.End.Lines.Count; i++)
            {
                EditorGUILayout.BeginVertical("box");

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Line {i + 1}", EditorStyles.boldLabel);

                if (GUILayout.Button("▲", GUILayout.Width(30)) && i > 0)
                {
                    Swap(branch.End.Lines, i, i - 1);
                    EditorUtility.SetDirty(data);
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("▼", GUILayout.Width(30)) && i < branch.End.Lines.Count - 1)
                {
                    Swap(branch.End.Lines, i, i + 1);
                    EditorUtility.SetDirty(data);
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("Remove", GUILayout.Width(80)))
                {
                    branch.End.Lines.RemoveAt(i);
                    EditorUtility.SetDirty(data);
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.EndHorizontal();

                branch.End.Lines[i].Speaker = EditorGUILayout.TextField("Speaker", branch.End.Lines[i].Speaker);
                branch.End.Lines[i].Text = EditorGUILayout.TextArea(branch.End.Lines[i].Text);

                EditorGUILayout.EndVertical();
            }

            if (GUILayout.Button("+ Add Line"))
            {
                branch.End.Lines.Add(new EndDialogueLine());
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }
        }
        else if (branch.End.Type == BranchEndType.Choice)
        {
            for (int i = 0; i < branch.End.choiceLine.Count; i++)
            {
                EditorGUILayout.BeginVertical("box");

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Choice {i + 1}", EditorStyles.boldLabel);

                if (GUILayout.Button("▲", GUILayout.Width(30)) && i > 0)
                {
                    Swap(branch.End.choiceLine, i, i - 1);
                    EditorUtility.SetDirty(data);
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("▼", GUILayout.Width(30)) && i < branch.End.choiceLine.Count - 1)
                {
                    Swap(branch.End.choiceLine, i, i + 1);
                    EditorUtility.SetDirty(data);
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("Remove", GUILayout.Width(80)))
                {
                    branch.End.choiceLine.RemoveAt(i);
                    EditorUtility.SetDirty(data);
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.EndHorizontal();

                branch.End.choiceLine[i].BranchText = EditorGUILayout.TextField("Branch", branch.End.choiceLine[i].BranchText);
                branch.End.choiceLine[i].Text = EditorGUILayout.TextField("Choice", branch.End.choiceLine[i].Text);

                EditorGUILayout.EndVertical();
            }

            if (GUILayout.Button("+ Add Choice"))
            {
                branch.End.choiceLine.Add(new ChoiceLine());
                EditorUtility.SetDirty(data);
                GUIUtility.ExitGUI();
            }
        }
        else if (branch.End.Type == BranchEndType.TextOrTimer)
        {
            branch.End.Lines[0].Speaker = EditorGUILayout.TextField("Speaker", branch.End.Lines[0].Speaker);
            branch.End.Lines[0].Text = EditorGUILayout.TextArea(branch.End.Lines[0].Text);
            branch.End.WaitTime = EditorGUILayout.FloatField("Wait Seconds", branch.End.WaitTime);
        }
    }

    void DrawCenterLabel(string text, GUIStyle style)
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        EditorGUILayout.LabelField(text, style, GUILayout.Width(200));
        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();
    }

    void Swap<T>(System.Collections.Generic.List<T> list, int a, int b)
    {
        T temp = list[a];
        list[a] = list[b];
        list[b] = temp;
    }
}