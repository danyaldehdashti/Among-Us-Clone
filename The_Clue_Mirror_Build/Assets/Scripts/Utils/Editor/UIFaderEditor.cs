using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(UIFader))]
[CanEditMultipleObjects]
public class UIFaderEditor : Editor
{
    private SerializedProperty _uiFadeType;
    private SerializedProperty _fadeAfterTime;
    private SerializedProperty _fadeInFadeOut;
    private void OnEnable()
    {
        _uiFadeType = serializedObject.FindProperty("_type");
        _fadeAfterTime = serializedObject.FindProperty("_fadeAfterTime");
        _fadeInFadeOut = serializedObject.FindProperty("_fadeInFadeOut");
    }

    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        serializedObject.Update();

        EditorGUILayout.PropertyField(_uiFadeType);
        if (_uiFadeType.enumValueIndex == (int)UIFadeType.FadeInFadeOut)
        {
            EditorGUILayout.PropertyField(_fadeInFadeOut);
            
        }
        else if (_uiFadeType.enumValueIndex == (int)UIFadeType.FadeAfterTime)
        {
            EditorGUILayout.PropertyField(_fadeAfterTime);
            //Show Properties For Fade After Time

        }
        serializedObject.ApplyModifiedProperties();
    }


}
