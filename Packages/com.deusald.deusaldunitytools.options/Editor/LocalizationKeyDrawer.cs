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
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace DeusaldUnityTools
{
    [CustomPropertyDrawer(typeof(LocalizationKeyAttribute))]
    public class LocalizationKeyDrawer : PropertyDrawer
    {
        private const float _BUTTON_WIDTH = 20f;

        private static readonly GUIContent _PickerButton = new("▾", "Pick a localization key");

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            if (!LocalizationKeys.HasProviders)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            Rect fieldRect  = new(position.x, position.y, position.width - _BUTTON_WIDTH - 2f, position.height);
            Rect buttonRect = new(position.xMax - _BUTTON_WIDTH, position.y, _BUTTON_WIDTH, position.height);
            EditorGUI.PropertyField(fieldRect, property, label);

            if (!GUI.Button(buttonRect, _PickerButton, EditorStyles.miniButton)) return;
            SerializedObject serializedObject = property.serializedObject;
            string           propertyPath     = property.propertyPath;
            new LocalizationKeyDropdown(LocalizationKeys.Collect(), key =>
            {
                serializedObject.Update();
                serializedObject.FindProperty(propertyPath).stringValue = key;
                serializedObject.ApplyModifiedProperties();
            }).Show(buttonRect);
        }
    }

    internal static class LocalizationKeys
    {
        private static List<Type>? _ProviderTypes;

        public static bool HasProviders => ProviderTypes.Count > 0;

        private static List<Type> ProviderTypes => _ProviderTypes ??= TypeCache.GetTypesDerivedFrom<IOptionsKeyProvider>()
                                                                               .Where(t => !t.IsAbstract && !t.IsInterface && t.GetConstructor(Type.EmptyTypes) != null)
                                                                               .ToList();

        public static List<string> Collect()
        {
            SortedSet<string> keys = new(StringComparer.Ordinal);
            foreach (Type providerType in ProviderTypes)
            {
                try
                {
                    IOptionsKeyProvider provider = (IOptionsKeyProvider)Activator.CreateInstance(providerType);
                    foreach (string key in provider.GetKeys())
                    {
                        if (!string.IsNullOrEmpty(key)) keys.Add(key);
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Localization key provider {providerType.Name} failed: {exception}");
                }
            }

            return keys.ToList();
        }
    }

    internal class LocalizationKeyDropdown : AdvancedDropdown
    {
        private readonly List<string>   _Keys;
        private readonly Action<string> _OnSelected;

        public LocalizationKeyDropdown(List<string> keys, Action<string> onSelected) : base(new AdvancedDropdownState())
        {
            _Keys       = keys;
            _OnSelected = onSelected;
            minimumSize = new Vector2(300f, 400f);
        }

        // Builds a tree from the '/' separated keys; searching matches the full key
        protected override AdvancedDropdownItem BuildRoot()
        {
            AdvancedDropdownItem                     root   = new("Localization Keys");
            Dictionary<string, AdvancedDropdownItem> groups = new();
            if (_Keys.Count == 0) root.AddChild(new AdvancedDropdownItem("No keys found") { enabled = false });

            foreach (string key in _Keys)
            {
                AdvancedDropdownItem parent = root;
                string[]             parts  = key.Split('/');
                for (int x = 0; x < parts.Length - 1; ++x)
                {
                    string groupPath = string.Join("/", parts, 0, x + 1);
                    if (!groups.TryGetValue(groupPath, out AdvancedDropdownItem group))
                    {
                        group = new AdvancedDropdownItem(parts[x]);
                        groups.Add(groupPath, group);
                        parent.AddChild(group);
                    }

                    parent = group;
                }

                parent.AddChild(new KeyItem(parts[^1], key));
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (item is KeyItem keyItem) _OnSelected(keyItem.Key);
        }

        private class KeyItem : AdvancedDropdownItem
        {
            public string Key { get; }

            public KeyItem(string name, string key) : base(name)
            {
                Key = key;
            }
        }
    }
}