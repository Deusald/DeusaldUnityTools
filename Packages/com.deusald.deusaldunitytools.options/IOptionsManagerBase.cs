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
using JetBrains.Annotations;

namespace DeusaldUnityTools
{
    [PublicAPI]
    public interface IOptionsManagerBase
    {
        public IReadOnlyList<OptionsPanel> Panels          { get; }
        public bool                        IsLoaded        { get; }
        public OptionPlatforms             CurrentPlatform { get; }

        public event Action<string>? OptionChanged;
        public event Action?         OptionsLoaded;
        public event Action<string>? ButtonTriggered;

        public bool TryGetOption(string optionId, out OptionData? option);
        public bool IsAvailable(OptionData option);

        public void ResetSectionToDefault(OptionsSection section);
        public void ResetAllToDefault();
        public void TriggerButton(string optionId);

        public string Localize(string key);
        public string GetIntOptionValueText(string optionId, int value);
        public void   CycleIntOption(string optionId, int direction);

        public void   UpdateIntOptionDataValue(string optionId, int newValue);
        public int    GetIntOptionDataValue(string optionId);
        public void   UpdateBoolOptionDataValue(string optionId, bool newValue);
        public bool   GetBoolOptionDataValue(string optionId);
        public void   UpdateStringOptionDataValue(string optionId, string newValue);
        public string GetStringOptionDataValue(string optionId);

        public string GetCustomIntOptionText(string optionId, int value);
        public int    GetCustomIntOptionMaxValue(string optionId);
    }
}