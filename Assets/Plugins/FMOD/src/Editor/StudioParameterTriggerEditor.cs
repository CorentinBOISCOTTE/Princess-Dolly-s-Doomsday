using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FMODUnity
{
    [CustomEditor(typeof(StudioParameterTrigger))]
    public class StudioParameterTriggerEditor : Editor
    {
        private SerializedProperty emitters;

        private bool[] expanded;
        private SerializedProperty tag;
        private StudioEventEmitter targetEmitter;
        private SerializedProperty trigger;

        private void OnEnable()
        {
            emitters = serializedObject.FindProperty("Emitters");
            trigger = serializedObject.FindProperty("TriggerEvent");
            tag = serializedObject.FindProperty("CollisionTag");
            targetEmitter = null;
            for (var i = 0; i < emitters.arraySize; i++)
            {
                targetEmitter =
                    emitters.GetArrayElementAtIndex(i).FindPropertyRelative("Target").objectReferenceValue as
                        StudioEventEmitter;
                if (targetEmitter != null)
                {
                    expanded = new bool[targetEmitter.GetComponents<StudioEventEmitter>().Length];
                    break;
                }
            }
        }

        public override void OnInspectorGUI()
        {
            StudioEventEmitter newTargetEmitter =
                EditorGUILayout.ObjectField(L10n.Tr("Target"), targetEmitter, typeof(StudioEventEmitter), true) as
                    StudioEventEmitter;
            if (newTargetEmitter != targetEmitter)
            {
                emitters.ClearArray();
                targetEmitter = newTargetEmitter;

                if (targetEmitter == null)
                {
                    serializedObject.ApplyModifiedProperties();
                    return;
                }

                var newEmitters = new List<StudioEventEmitter>();
                targetEmitter.GetComponents(newEmitters);
                expanded = new bool[newEmitters.Count];
                foreach (StudioEventEmitter emitter in newEmitters)
                {
                    emitters.InsertArrayElementAtIndex(0);
                    emitters.GetArrayElementAtIndex(0).FindPropertyRelative("Target").objectReferenceValue = emitter;
                }
            }

            if (targetEmitter == null) return;

            EditorGUILayout.PropertyField(trigger, new GUIContent(L10n.Tr("Trigger")));

            if (trigger.enumValueIndex >= (int)EmitterGameEvent.TriggerEnter &&
                trigger.enumValueIndex <= (int)EmitterGameEvent.TriggerExit2D)
                tag.stringValue = EditorGUILayout.TagField("Collision Tag", tag.stringValue);

            var localEmitters = new List<StudioEventEmitter>();
            targetEmitter.GetComponents(localEmitters);

            var emitterIndex = 0;
            foreach (StudioEventEmitter emitter in localEmitters)
            {
                SerializedProperty emitterProperty = null;
                for (var i = 0; i < emitters.arraySize; i++)
                    if (emitters.GetArrayElementAtIndex(i).FindPropertyRelative("Target").objectReferenceValue ==
                        emitter)
                    {
                        emitterProperty = emitters.GetArrayElementAtIndex(i);
                        break;
                    }

                // New emitter component added to game object since we last looked
                if (emitterProperty == null)
                {
                    emitters.InsertArrayElementAtIndex(0);
                    emitterProperty = emitters.GetArrayElementAtIndex(0);
                    emitterProperty.FindPropertyRelative("Target").objectReferenceValue = emitter;
                }

                if (!emitter.EventReference.IsNull)
                {
                    expanded[emitterIndex] =
                        EditorGUILayout.Foldout(expanded[emitterIndex], emitter.EventReference.Path);
                    if (expanded[emitterIndex])
                    {
                        EditorEventRef eventRef = EventManager.EventFromGUID(emitter.EventReference.Guid);

                        foreach (EditorParamRef paramRef in eventRef.LocalParameters)
                        {
                            var set = false;
                            var index = -1;
                            for (var i = 0; i < emitterProperty.FindPropertyRelative("Params").arraySize; i++)
                                if (emitterProperty.FindPropertyRelative("Params").GetArrayElementAtIndex(i)
                                        .FindPropertyRelative("Name").stringValue == paramRef.Name)
                                {
                                    index = i;
                                    set = true;
                                    break;
                                }

                            EditorGUILayout.BeginHorizontal();
                            EditorGUILayout.PrefixLabel(paramRef.Name);
                            var newSet = GUILayout.Toggle(set, "");
                            if (!set && newSet)
                            {
                                index = 0;
                                emitterProperty.FindPropertyRelative("Params").InsertArrayElementAtIndex(0);
                                emitterProperty.FindPropertyRelative("Params").GetArrayElementAtIndex(0)
                                    .FindPropertyRelative("Name").stringValue = paramRef.Name;
                                emitterProperty.FindPropertyRelative("Params").GetArrayElementAtIndex(0)
                                    .FindPropertyRelative("Value").floatValue = 0;
                            }

                            if (set && !newSet)
                                emitterProperty.FindPropertyRelative("Params").DeleteArrayElementAtIndex(index);
                            set = newSet;

                            if (set)
                            {
                                SerializedProperty valueProperty = emitterProperty.FindPropertyRelative("Params")
                                    .GetArrayElementAtIndex(index).FindPropertyRelative("Value");
                                valueProperty.floatValue =
                                    EditorUtils.DrawParameterValueLayout(valueProperty.floatValue, paramRef);
                            }
                            else
                            {
                                using (new EditorGUI.DisabledScope(true))
                                {
                                    EditorUtils.DrawParameterValueLayout(0, paramRef);
                                }
                            }

                            EditorGUILayout.EndHorizontal();
                        }
                    }
                }

                emitterIndex++;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}