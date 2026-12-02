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

using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeusaldUnityTools
{
    [CustomPropertyDrawer(typeof(Vector2RangeAttribute))]
    public class Vector2RangeDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.Vector2) return new Label($"{property.displayName}: use Vector2Range with Vector2 only");

            Vector2RangeAttribute range = (Vector2RangeAttribute)attribute;
            VisualElement         root  = new();

            root.Add(CreateSlider(property, "x", $"{preferredLabel} X", range));
            root.Add(CreateSlider(property, "y", $"{preferredLabel} Y", range));
            return root;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight * 2f + EditorGUIUtility.standardVerticalSpacing;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            Vector2RangeAttribute range = (Vector2RangeAttribute)attribute;
            Rect                  line  = new(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

            EditorGUI.Slider(line, property.FindPropertyRelative("x"), range.Min, range.Max, $"{label.text} X");
            line.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.Slider(line, property.FindPropertyRelative("y"), range.Min, range.Max, $"{label.text} Y");
        }

        private static Slider CreateSlider(SerializedProperty property, string axis, string label, Vector2RangeAttribute range)
        {
            Slider slider = new(label, range.Min, range.Max) { showInputField = true, tooltip = property.tooltip };
            slider.AddToClassList(BaseField<float>.alignedFieldUssClassName);
            slider.BindProperty(property.FindPropertyRelative(axis));
            return slider;
        }
    }
}
