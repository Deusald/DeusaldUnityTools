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
    [Serializable]
    public struct PlatformValue<T>
    {
        public OptionPlatforms Platforms;
        public T               Value;
    }

    [PublicAPI]
    public abstract class OptionData : ScriptableObject
    {
        [SerializeField, Tooltip("Name of the generated property and the save key. Has to be a C# identifier, unique among all options.")]
        private string _OptionId = "";

        [SerializeField, Tooltip("Generates the property as virtual, so a manager can override it, e.g. in tests.")]
        private bool _MakePropertyVirtual;

        [SerializeField, LocalizationKey, Tooltip("Localization key, passed to the manager's Localize.")]
        private string _TitleKey = "";

        [SerializeField, LocalizationKey, Tooltip("Localization key, passed to the manager's Localize.")]
        private string _DescriptionKey = "";

        [SerializeField, Tooltip("Platforms the option exists on. Elsewhere it isn't loaded, saved or reset.")]
        private OptionPlatforms _AvailableOnPlatforms = OptionPlatforms.All;

        public          string          OptionId             => _OptionId;
        public          bool            PropertyIsVirtual    => _MakePropertyVirtual;
        public          string          TitleKey             => _TitleKey;
        public          string          DescriptionKey       => _DescriptionKey;
        public          OptionPlatforms AvailableOnPlatforms => _AvailableOnPlatforms;
        public abstract Type            StoredType           { get; }

        public bool HasOptionId => !string.IsNullOrEmpty(_OptionId);

        public bool IsAvailableOn(OptionPlatforms platforms)
        {
            return (_AvailableOnPlatforms & platforms) != 0;
        }

        // The first override that covers the platform wins, otherwise the default value
        protected static T GetPlatformValue<T>(T defaultValue, PlatformValue<T>[] platformValues, OptionPlatforms platforms)
        {
            foreach (PlatformValue<T> platformValue in platformValues)
            {
                if ((platformValue.Platforms & platforms) != 0) return platformValue.Value;
            }

            return defaultValue;
        }
    }
}