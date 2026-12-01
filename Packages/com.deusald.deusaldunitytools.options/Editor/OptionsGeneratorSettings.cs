// MIT License

// DeusaldUnityTools:
// Copyright (c) 2020 Adam "Deusald" Orliński

// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:

// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.

// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

#nullable enable

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DeusaldUnityTools
{
    [FilePath("ProjectSettings/DeusaldOptionsGenerator.asset", FilePathAttribute.Location.ProjectFolder)]
    internal class OptionsGeneratorSettings : ScriptableSingleton<OptionsGeneratorSettings>
    {
        [SerializeField, Tooltip("Folder the generated scripts are written to.")]
        private string _OutputFolder = "Assets/Scripts/Options";

        [SerializeField, Tooltip("Namespace of the generated types. Empty for the global namespace.")]
        private string _Namespace = "";

        [SerializeField] private string _ClassName     = "GeneratedOptionsManager";
        [SerializeField] private string _InterfaceName = "IGeneratedOptionsManager";

        public string OutputFolder  => _OutputFolder;
        public string Namespace     => _Namespace;
        public string ClassName     => _ClassName;
        public string InterfaceName => _InterfaceName;

        public void SaveSettings()
        {
            Save(true);
        }
    }

    internal static class OptionsGeneratorSettingsProvider
    {
        [SettingsProvider]
        public static SettingsProvider Create()
        {
            return new SettingsProvider("Project/Options Generator", SettingsScope.Project)
            {
                guiHandler = _ => DrawGUI(),
                keywords   = new HashSet<string> { "Options", "Generator", "Deusald" }
            };
        }

        private static void DrawGUI()
        {
            OptionsGeneratorSettings settings = OptionsGeneratorSettings.instance;
            settings.hideFlags = HideFlags.HideAndDontSave & ~HideFlags.NotEditable;
            SerializedObject serializedSettings = new(settings);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(serializedSettings.FindProperty("_OutputFolder"));
            EditorGUILayout.PropertyField(serializedSettings.FindProperty("_Namespace"));
            EditorGUILayout.PropertyField(serializedSettings.FindProperty("_ClassName"));
            EditorGUILayout.PropertyField(serializedSettings.FindProperty("_InterfaceName"));
            if (EditorGUI.EndChangeCheck())
            {
                serializedSettings.ApplyModifiedPropertiesWithoutUndo();
                settings.SaveSettings();
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Generate Options Manager", GUILayout.Width(200))) OptionsManagerGenerator.Generate();
        }
    }
}