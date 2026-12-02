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
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

namespace DeusaldUnityTools
{
    // The typed members come from the class Tools/Options/Generate Options Manager writes, which derives from this one
    [PublicAPI]
    public abstract class OptionsManagerBase : MonoBehaviour, IOptionsManagerBase
    {
        [SerializeField] private OptionsPanel[] _OptionsPanels = Array.Empty<OptionsPanel>();

        public IReadOnlyList<OptionsPanel> Panels   => _OptionsPanels;
        public bool                        IsLoaded { get; private set; }

        public event Action<string>? OptionChanged;
        public event Action?         OptionsLoaded;
        public event Action<string>? ButtonTriggered;

        // Override to use your own platform detection
        public virtual OptionPlatforms CurrentPlatform => OptionPlatformsUtility.Current;

        // Override to hold saving back, e.g. while the player is touching the screen
        protected virtual bool CanSaveNow => true;

        // Start of the PlayerPrefs keys of the options. Changing it loses the options saved under the old keys, so it is set in code, not in the inspector
        protected virtual string PlayerPrefsPrefix => "Options.";

        private Dictionary<string, OptionData>? _Options;
        private bool                            _ListenForOptionChanges;
        private bool                            _SaveRequested;
        private bool                            _Saving;

        private Dictionary<string, OptionData> Options => _Options ??= CollectOptions();

        protected virtual void Start()
        {
            LoadAsync().Forget();
        }

        protected virtual void Update()
        {
            if (_SaveRequested && !_Saving && CanSaveNow) SaveAsync().Forget();
        }

        protected virtual void OnApplicationPause(bool paused)
        {
            if (paused && _SaveRequested && !_Saving) SaveAsync().Forget();
        }

        public bool TryGetOption(string optionId, out OptionData? option)
        {
            return Options.TryGetValue(optionId, out option);
        }

        public bool IsAvailable(OptionData option)
        {
            return option.HasOptionId && option.IsAvailableOn(CurrentPlatform);
        }

        public void ResetSectionToDefault(OptionsSection section)
        {
            _ListenForOptionChanges = false;
            SetSectionToDefault(section);
            _ListenForOptionChanges = true;
            _SaveRequested          = true;
        }

        public void ResetAllToDefault()
        {
            _ListenForOptionChanges = false;
            foreach (OptionsPanel panel in _OptionsPanels)
            {
                foreach (OptionsSection section in panel.Sections) SetSectionToDefault(section);
            }

            _ListenForOptionChanges = true;
            _SaveRequested          = true;
        }

        public virtual void TriggerButton(string optionId)
        {
            ButtonTriggered?.Invoke(optionId);
        }

        // Turns the title, description and value text keys of the options into text. Returns the key until overridden
        public virtual string Localize(string key)
        {
            return key;
        }

        public string GetIntOptionValueText(string optionId, int value)
        {
            if (!TryGetOption(optionId, out OptionData? option) || option is not IntOptionData intOption) return value.ToString();
            if (intOption.IntValuesType == IntValuesType.Custom) return GetCustomIntOptionText(optionId, value);

            return intOption.ShowIntOptionAs switch
            {
                ShowIntOptionAs.NumberWithPercent => $"{value}%",
                ShowIntOptionAs.Seconds           => $"{value / 1000f:F2}s",
                ShowIntOptionAs.String            => intOption.TryGetValueText(value, out string text) ? text : value.ToString(),
                ShowIntOptionAs.Localization      => intOption.TryGetValueText(value, out string key) ? Localize(key) : value.ToString(),
                _                                 => value.ToString()
            };
        }

        // Moves an int option to its next (direction > 0) or previous value, wrapping around at the ends
        public void CycleIntOption(string optionId, int direction)
        {
            if (direction == 0 || !TryGetOption(optionId, out OptionData? option) || option is not IntOptionData intOption) return;
            int current = GetIntOptionDataValue(optionId);
            int step    = Math.Sign(direction);

            switch (intOption.IntValuesType)
            {
                case IntValuesType.MinMax:
                {
                    int next = current + step * intOption.Increment;
                    if (next > intOption.MaxValue) next = intOption.MinValue;
                    if (next < intOption.MinValue) next = intOption.MaxValue;
                    UpdateIntOptionDataValue(optionId, next);
                    break;
                }
                case IntValuesType.ValueList:
                {
                    int[] values = intOption.PossibleValues;
                    if (values.Length == 0) return;
                    int index = Math.Max(Array.IndexOf(values, current), 0);
                    index = (index + step + values.Length) % values.Length;
                    UpdateIntOptionDataValue(optionId, values[index]);
                    break;
                }
                case IntValuesType.Custom:
                {
                    int count = GetCustomIntOptionMaxValue(optionId) + 1;
                    if (count <= 0) return;
                    UpdateIntOptionDataValue(optionId, ((current + step) % count + count) % count);
                    break;
                }
            }
        }

        public abstract void   UpdateIntOptionDataValue(string optionId, int newValue);
        public abstract int    GetIntOptionDataValue(string optionId);
        public abstract void   UpdateBoolOptionDataValue(string optionId, bool newValue);
        public abstract bool   GetBoolOptionDataValue(string optionId);
        public abstract void   UpdateStringOptionDataValue(string optionId, string newValue);
        public abstract string GetStringOptionDataValue(string optionId);
        public abstract string GetCustomIntOptionText(string optionId, int value);
        public abstract int    GetCustomIntOptionMaxValue(string optionId);

        protected abstract int GetCustomIntOptionDefaultValue(string optionId);

        // Called by the generated setters
        protected void RaiseOptionChanged(string optionId)
        {
            OptionChanged?.Invoke(optionId);
            if (_ListenForOptionChanges) _SaveRequested = true;
        }

        // Override both to store the options elsewhere, e.g. in the cloud. Values are bool, int or string
        protected virtual UniTask<Dictionary<string, object>> LoadOptionsAsync()
        {
            Dictionary<string, object> result = new();
            foreach (OptionData option in Options.Values)
            {
                string key = PlayerPrefsPrefix + option.OptionId;
                if (!IsAvailable(option) || !PlayerPrefs.HasKey(key)) continue;

                switch (option)
                {
                    case BoolOptionData:   result[option.OptionId] = PlayerPrefs.GetInt(key) != 0; break;
                    case IntOptionData:    result[option.OptionId] = PlayerPrefs.GetInt(key); break;
                    case StringOptionData: result[option.OptionId] = PlayerPrefs.GetString(key); break;
                }
            }

            return UniTask.FromResult(result);
        }

        protected virtual UniTask SaveOptionsAsync(Dictionary<string, object> options)
        {
            foreach (KeyValuePair<string, object> pair in options)
            {
                string key = PlayerPrefsPrefix + pair.Key;
                switch (pair.Value)
                {
                    case bool boolValue:     PlayerPrefs.SetInt(key, boolValue ? 1 : 0); break;
                    case int intValue:       PlayerPrefs.SetInt(key, intValue); break;
                    case string stringValue: PlayerPrefs.SetString(key, stringValue); break;
                }
            }

            PlayerPrefs.Save();
            return UniTask.CompletedTask;
        }

        private async UniTaskVoid LoadAsync()
        {
            _ListenForOptionChanges = false;

            try
            {
                Dictionary<string, object> loadedOptions = await LoadOptionsAsync();
                foreach (OptionData option in Options.Values)
                {
                    if (!IsAvailable(option) || option.StoredType == typeof(void)) continue;
                    // Options added since the last save get their default value
                    if (loadedOptions.TryGetValue(option.OptionId, out object loadedValue) && TrySetValue(option, loadedValue)) continue;
                    SetValue(option, GetDefaultValue(option));
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to load options, falling back to the defaults. {exception}");
                foreach (OptionData option in Options.Values)
                {
                    if (IsAvailable(option)) SetValue(option, GetDefaultValue(option));
                }

                _SaveRequested = true;
            }

            _ListenForOptionChanges = true;
            IsLoaded                = true;
            OptionsLoaded?.Invoke();
        }

        private async UniTaskVoid SaveAsync()
        {
            _Saving        = true;
            _SaveRequested = false;

            try
            {
                await SaveOptionsAsync(GetSaveDictionary());
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to save options. {exception}");
            }
            finally
            {
                _Saving = false;
            }
        }

        private Dictionary<string, object> GetSaveDictionary()
        {
            Dictionary<string, object> result = new();
            foreach (OptionData option in Options.Values)
            {
                if (!IsAvailable(option)) continue;

                switch (option)
                {
                    case BoolOptionData:   result[option.OptionId] = GetBoolOptionDataValue(option.OptionId); break;
                    case IntOptionData:    result[option.OptionId] = GetIntOptionDataValue(option.OptionId); break;
                    case StringOptionData: result[option.OptionId] = GetStringOptionDataValue(option.OptionId); break;
                }
            }

            return result;
        }

        private void SetSectionToDefault(OptionsSection section)
        {
            foreach (OptionData option in section.Options)
            {
                if (option != null && IsAvailable(option)) SetValue(option, GetDefaultValue(option));
            }
        }

        private object? GetDefaultValue(OptionData option)
        {
            return option switch
            {
                BoolOptionData boolOption                                         => boolOption.GetDefaultValue(CurrentPlatform),
                IntOptionData { IntValuesType: IntValuesType.Custom } intOption => GetCustomIntOptionDefaultValue(intOption.OptionId),
                IntOptionData intOption                                           => intOption.GetDefaultValue(CurrentPlatform),
                StringOptionData stringOption                                     => stringOption.DefaultValue,
                _                                                                 => null
            };
        }

        private bool TrySetValue(OptionData option, object value)
        {
            try
            {
                SetValue(option, value);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Saved value of option {option.OptionId} is invalid, using its default. {exception.Message}");
                return false;
            }
        }

        private void SetValue(OptionData option, object? value)
        {
            switch (option)
            {
                case BoolOptionData:   UpdateBoolOptionDataValue(option.OptionId, Convert.ToBoolean(value)); break;
                case IntOptionData:    UpdateIntOptionDataValue(option.OptionId, Convert.ToInt32(value)); break;
                case StringOptionData: UpdateStringOptionDataValue(option.OptionId, Convert.ToString(value) ?? ""); break;
            }
        }

        private Dictionary<string, OptionData> CollectOptions()
        {
            Dictionary<string, OptionData> result = new();
            foreach (OptionsPanel panel in _OptionsPanels)
            {
                if (panel == null) continue;
                foreach (OptionsSection section in panel.Sections)
                {
                    if (section == null) continue;
                    foreach (OptionData option in section.Options)
                    {
                        if (option == null || !option.HasOptionId) continue;
                        if (result.TryGetValue(option.OptionId, out OptionData existing) && existing != option)
                        {
                            Debug.LogError($"Options {existing.name} and {option.name} share the id {option.OptionId}", option);
                            continue;
                        }

                        result[option.OptionId] = option;
                    }
                }
            }

            return result;
        }
    }
}