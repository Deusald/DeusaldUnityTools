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
using JetBrains.Annotations;
using UnityEngine;

namespace DeusaldUnityTools
{
    [PublicAPI]
    public enum IntOptionInteractionType
    {
        Value,
        Slider
    }

    [PublicAPI]
    public enum IntValuesType
    {
        MinMax,    // MinValue to MaxValue in steps of Increment
        ValueList, // one of PossibleValues
        Custom     // range, default and texts come from the manager's generated methods
    }

    [PublicAPI]
    public enum ShowIntOptionAs
    {
        Number,
        NumberWithPercent,
        Localization, // ValueTexts hold localization keys
        Seconds,      // the value is in milliseconds
        String        // ValueTexts hold the texts
    }

    [PublicAPI]
    [Serializable]
    public struct IntOptionValueText
    {
        public int Value;

        [LocalizationKey, Tooltip("A localization key when the option shows values as Localization, otherwise the text itself.")]
        public string Text;
    }

    [PublicAPI]
    [CreateAssetMenu(fileName = "IntOptionData", menuName = "Deusald/Options/Int Option")]
    public class IntOptionData : OptionData
    {
        [SerializeField] private IntOptionInteractionType _InteractionType;
        [SerializeField] private IntValuesType            _IntValuesType;
        [SerializeField] private int                      _MinValue;
        [SerializeField] private int                      _MaxValue;
        [SerializeField] private int                      _Increment             = 1;
        [SerializeField] private int[]                    _PossibleValues        = Array.Empty<int>();
        [SerializeField] private int                      _SliderButtonIncrement = 1;
        [SerializeField] private int                      _DefaultValue;
        [SerializeField] private PlatformValue<int>[]     _PlatformDefaultValues = Array.Empty<PlatformValue<int>>();
        [SerializeField] private ShowIntOptionAs          _ShowIntOptionAs       = ShowIntOptionAs.Number;
        [SerializeField] private IntOptionValueText[]     _ValueTexts            = Array.Empty<IntOptionValueText>();
        [SerializeField] private bool                     _CastValueToEnum;

        [SerializeField, Tooltip("Full name of the enum, e.g. MyGame.Language. The generated property uses this type.")]
        private string _EnumTypeName = "";

        public override Type                     StoredType            => typeof(int);
        public          IntOptionInteractionType InteractionType       => _InteractionType;
        public          IntValuesType            IntValuesType         => _IntValuesType;
        public          int                      MinValue              => _MinValue;
        public          int                      MaxValue              => _MaxValue;
        public          int                      Increment             => _Increment;
        public          int[]                    PossibleValues        => _PossibleValues;
        public          int                      SliderButtonIncrement => _SliderButtonIncrement;
        public          ShowIntOptionAs          ShowIntOptionAs       => _ShowIntOptionAs;
        public          IntOptionValueText[]     ValueTexts            => _ValueTexts;
        public          bool                     CastValueToEnum       => _CastValueToEnum;
        public          string                   EnumTypeName          => _EnumTypeName;

        public int GetDefaultValue(OptionPlatforms platforms)
        {
            return GetPlatformValue(_DefaultValue, _PlatformDefaultValues, platforms);
        }

        public bool TryGetValueText(int value, out string text)
        {
            foreach (IntOptionValueText valueText in _ValueTexts)
            {
                if (valueText.Value != value) continue;
                text = valueText.Text;
                return true;
            }

            text = "";
            return false;
        }

        private void OnValidate()
        {
            if (_InteractionType == IntOptionInteractionType.Slider) _IntValuesType = IntValuesType.MinMax;
            if (_Increment < 1) _Increment                                         = 1;
            if (_SliderButtonIncrement < 1) _SliderButtonIncrement                 = 1;
        }

    }
}