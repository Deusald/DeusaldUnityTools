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

using System;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace DeusaldUnityTools
{
    /// <summary>
    /// Draws every enum with at least <see cref="SEARCHABLE_THRESHOLD"/> values as a searchable dropdown;
    /// smaller enums keep the standard popup and [Flags] enums the standard mask field.
    /// </summary>
    [CustomPropertyDrawer(typeof(Enum), true)]
    public class SearchableEnumDrawer : PropertyDrawer
    {
        public const int SEARCHABLE_THRESHOLD = 16;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Enum)
            {
                EditorGUI.LabelField(position, label.text, "Use SearchableEnumDrawer with enums only");
                return;
            }

            label = EditorGUI.BeginProperty(position, label, property);

            if (IsFlags())
            {
                DrawFlags(position, property, label);
            }
            else if (property.enumNames.Length < SEARCHABLE_THRESHOLD)
            {
                DrawPopup(position, property, label);
            }
            else
            {
                DrawSearchable(position, property, label);
            }

            EditorGUI.EndProperty();
        }

        private bool IsFlags()
        {
            if (fieldInfo == null) return false;
            Type type = fieldInfo.FieldType.IsArray ? fieldInfo.FieldType.GetElementType()! : fieldInfo.FieldType;
            if (type.IsGenericType) type = type.GetGenericArguments()[0];
            return type.IsEnum && type.IsDefined(typeof(FlagsAttribute), false);
        }

        private static void DrawFlags(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginChangeCheck();
            int value = EditorGUI.MaskField(position, label, property.enumValueFlag, property.enumDisplayNames);
            if (EditorGUI.EndChangeCheck()) property.enumValueFlag = value;
        }

        private static void DrawPopup(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginChangeCheck();
            int index = EditorGUI.Popup(position, label.text, property.enumValueIndex, property.enumDisplayNames);
            if (EditorGUI.EndChangeCheck()) property.enumValueIndex = index;
        }

        private static void DrawSearchable(Rect position, SerializedProperty property, GUIContent label)
        {
            Rect       buttonRect   = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Keyboard), label);
            int        index        = property.enumValueIndex;
            string[]   displayNames = property.enumDisplayNames;
            GUIContent current      = new(EditorGUI.showMixedValue ? "—" : index >= 0 && index < displayNames.Length ? displayNames[index] : "<Unknown>");

            if (!EditorGUI.DropdownButton(buttonRect, current, FocusType.Keyboard)) return;
            SerializedObject serializedObject = property.serializedObject;
            string           propertyPath     = property.propertyPath;

            new SearchableEnumDropdown(property.displayName, displayNames, selected =>
            {
                serializedObject.Update();
                serializedObject.FindProperty(propertyPath).enumValueIndex = selected;
                serializedObject.ApplyModifiedProperties();
            }).Show(buttonRect);
        }
    }

    internal class SearchableEnumDropdown : AdvancedDropdown
    {
        private readonly string      _Title;
        private readonly string[]    _DisplayNames;
        private readonly Action<int> _OnSelected;

        public SearchableEnumDropdown(string title, string[] displayNames, Action<int> onSelected) : base(new AdvancedDropdownState())
        {
            _Title        = title;
            _DisplayNames = displayNames;
            _OnSelected   = onSelected;
            minimumSize   = new Vector2(250f, 400f);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            AdvancedDropdownItem root = new(_Title);
            for (int x = 0; x < _DisplayNames.Length; ++x) root.AddChild(new AdvancedDropdownItem(_DisplayNames[x]));
            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            // AddChild gives every item its own id in newer Unity versions, so the picked value is found by its name
            int index = Array.IndexOf(_DisplayNames, item.name);
            if (index >= 0) _OnSelected(index);
        }
    }
}
