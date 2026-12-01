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

using System.Text.RegularExpressions;
using UnityEditor;

namespace DeusaldUnityTools
{
    [CustomEditor(typeof(OptionData), true)]
    public class OptionDataEditor : Editor
    {
        private static readonly Regex _IdentifierRegex = new("^[A-Za-z_][A-Za-z0-9_]*$");

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            string optionId = serializedObject.FindProperty("_OptionId").stringValue;
            if (!_IdentifierRegex.IsMatch(optionId))
            {
                EditorGUILayout.HelpBox("The option id has to be a C# identifier: it names the generated property and the save key.", MessageType.Warning);
            }

            SerializedProperty property      = serializedObject.GetIterator();
            bool               enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (!IsShown(property.name)) continue;
                using (new EditorGUI.DisabledScope(property.name == "m_Script"))
                {
                    EditorGUILayout.PropertyField(property, true);
                }

                DrawAfter(property.name);
            }

            serializedObject.ApplyModifiedProperties();
        }

        protected virtual bool IsShown(string propertyName)
        {
            return true;
        }

        protected virtual void DrawAfter(string propertyName) { }
    }
}