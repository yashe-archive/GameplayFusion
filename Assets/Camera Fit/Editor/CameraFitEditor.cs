using System;
using UnityEditor;
using UnityEngine;

namespace Camera_Fit.Editor
{
    [CustomEditor(typeof(CameraFit), true)]
    public class CameraFitEditor : UnityEditor.Editor
    {
        private SerializedProperty _heightProp;
        private SerializedProperty _widthProp;
        private SerializedProperty _vFovProp;
        private SerializedProperty _hFovProp;
        private SerializedProperty _sizeVProp;
        private SerializedProperty _sizeHProp;
        private SerializedProperty _modeProp;
        private SerializedProperty _cameraProp;

        private void OnEnable()
        {
            _heightProp = serializedObject.FindProperty("_mainAreaHeight");
            _widthProp = serializedObject.FindProperty("_mainAreaWidth");
            _vFovProp = serializedObject.FindProperty("_verticalFOV");
            _hFovProp = serializedObject.FindProperty("_horizontalFOV");
            _modeProp = serializedObject.FindProperty("_adjustMode");
            _sizeVProp = serializedObject.FindProperty("_verticalSize");
            _sizeHProp = serializedObject.FindProperty("_horizontalSize");
            _cameraProp = serializedObject.FindProperty("_ct");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(_modeProp);
            var md = (CameraFit.Mode)_modeProp.enumValueIndex;
            var ct = (CameraFit.CameraType)_cameraProp.enumValueIndex;
            switch (ct)
            {
                case CameraFit.CameraType.Perspective:                
                    switch (md)
                    {
                        case CameraFit.Mode.FixedHeight:
                            EditorGUILayout.PropertyField(_vFovProp, new GUIContent("Vertical FOV"));
                            break;
                        case CameraFit.Mode.FixedWidth:
                            EditorGUILayout.PropertyField(_hFovProp, new GUIContent("Horizontal FOV"));
                            break;
                        case CameraFit.Mode.Dynamic:
                            AspectRatioMenu();
                            EditorGUILayout.PropertyField(_hFovProp, new GUIContent("Main Area Horiz FOV"));
                            EditorGUILayout.PropertyField(_vFovProp, new GUIContent("Main Area Vert FOV"));
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }                
                    break;
                case CameraFit.CameraType.Orthographic:                
                    switch (md)
                    {
                        case CameraFit.Mode.FixedHeight:
                            EditorGUILayout.PropertyField(_sizeVProp, new GUIContent("Vertical Size"));
                            break;
                        case CameraFit.Mode.FixedWidth:
                            EditorGUILayout.PropertyField(_sizeHProp, new GUIContent("Horizontal Size"));
                            break;
                        case CameraFit.Mode.Dynamic:
                            AspectRatioMenu();
                            EditorGUILayout.PropertyField(_sizeHProp, new GUIContent("Main Area Horiz Size"));
                            EditorGUILayout.PropertyField(_sizeVProp, new GUIContent("Main Area Vert Size"));
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }                
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }        
            serializedObject.ApplyModifiedProperties();
        }

        private void AspectRatioMenu()
        {

            EditorGUILayout.LabelField("Main Area Aspect Ratio");
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(_widthProp, new GUIContent());
            if (_widthProp.floatValue < 1)
            {
                _widthProp.floatValue = 1;
            }

            EditorGUILayout.PropertyField(_heightProp, new GUIContent());
            if (_heightProp.floatValue < 1)
            {
                _heightProp.floatValue = 1;
            }

            EditorGUILayout.EndHorizontal();
        }

    }
}