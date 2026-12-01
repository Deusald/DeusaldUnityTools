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
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace DeusaldUnityTools
{
    [PublicAPI]
    [CreateAssetMenu(fileName = "AudioAsset", menuName = "Deusald/Audio Asset", order = 0)]
    public class AudioAsset : ScriptableObject
    {
        [field: SerializeField] public AudioClip[] AudioClips { get; private set; } = Array.Empty<AudioClip>();

        [field: SerializeField, FormerlySerializedAs("<AudioType>k__BackingField")]
        public AudioChannel Channel { get; private set; } = AudioChannel.Sound;

        [field: SerializeField] public float VolumeMin     { get; private set; } = 1.0f;
        [field: SerializeField] public float VolumeMax     { get; private set; } = 1.0f;
        [field: SerializeField] public float PitchMin      { get; private set; } = 1.0f;
        [field: SerializeField] public float PitchMax      { get; private set; } = 1.0f;
        [field: SerializeField] public bool  IsLooped      { get; private set; }
        [field: SerializeField] public bool  BypassEffects { get; private set; }
        [field: SerializeField] public float MinInterval   { get; private set; }

        public bool HasClips => AudioClips is { Length: > 0 };

        public AudioClip GetRandomAudioClip()
        {
            return AudioClips[Random.Range(0, AudioClips.Length)];
        }

        public float GetRandomVolume()
        {
            return Random.Range(VolumeMin, VolumeMax);
        }

        public float GetRandomPitch()
        {
            return Random.Range(PitchMin, PitchMax);
        }
    }
}