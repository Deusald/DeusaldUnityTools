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
using System.Linq;
using UnityEditor;

namespace DeusaldUnityTools
{
    [CustomEditor(typeof(IntOptionData), true)]
    public class IntOptionDataEditor : OptionDataEditor
    {
        protected override bool IsShown(string propertyName)
        {
            IntOptionInteractionType interaction = (IntOptionInteractionType)serializedObject.FindProperty("_InteractionType").enumValueIndex;
            IntValuesType            valuesType  = (IntValuesType)serializedObject.FindProperty("_IntValuesType").enumValueIndex;
            ShowIntOptionAs          showAs      = (ShowIntOptionAs)serializedObject.FindProperty("_ShowIntOptionAs").enumValueIndex;
            bool                     isCustom    = valuesType == IntValuesType.Custom;

            return propertyName switch
            {
                "_IntValuesType"                               => interaction != IntOptionInteractionType.Slider,
                "_MinValue" or "_MaxValue" or "_Increment"     => valuesType == IntValuesType.MinMax,
                "_PossibleValues"                              => valuesType == IntValuesType.ValueList,
                "_SliderButtonIncrement"                       => interaction == IntOptionInteractionType.Slider,
                "_DefaultValue" or "_PlatformDefaultValues"    => !isCustom,
                "_ShowIntOptionAs"                             => !isCustom,
                "_ValueTexts"                                  => !isCustom && showAs is ShowIntOptionAs.Localization or ShowIntOptionAs.String,
                "_EnumTypeName"                                => serializedObject.FindProperty("_CastValueToEnum").boolValue,
                _                                              => true
            };
        }

        protected override void DrawAfter(string propertyName)
        {
            if (propertyName == "_IntValuesType" && (IntValuesType)serializedObject.FindProperty("_IntValuesType").enumValueIndex == IntValuesType.Custom)
            {
                EditorGUILayout.HelpBox("The manager implements this option's text, max value and default value (generated abstract methods).", MessageType.Info);
            }

            if (propertyName != "_EnumTypeName") return;
            Type? enumType = OptionEnumTypes.Find(((IntOptionData)target).EnumTypeName);
            if (enumType == null)
            {
                EditorGUILayout.HelpBox("No enum with this full name was found.", MessageType.Error);
                return;
            }

            string values = string.Join("\n", Enum.GetValues(enumType).Cast<object>().Select(v => $"{Convert.ToInt32(v)} => {v}"));
            EditorGUILayout.HelpBox(values, MessageType.None);
        }
    }
}