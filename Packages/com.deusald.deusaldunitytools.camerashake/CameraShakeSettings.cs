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

using JetBrains.Annotations;
using UnityEngine;

namespace DeusaldUnityTools
{
    /// <summary>
    /// How one camera shake looks: its noise, how it fades out, how fast, how strong and how long.
    /// </summary>
    [PublicAPI]
    [CreateAssetMenu(fileName = "CameraShakeSettings", menuName = "Deusald/Camera Shake Settings", order = 0)]
    public class CameraShakeSettings : ScriptableObject
    {
        #region Variables

        private const float _LAYER_SEED_STEP = 37.17f;

        #endregion Variables

        #region Properties

        [field: SerializeField, Tooltip("Noise layers added together. Each axis has its own frequency and amplitude.")]
        public CameraShakeNoiseLayer[] NoiseLayers { get; private set; } =
        {
            new CameraShakeNoiseLayer(new Vector3(8f,  9f,  0f), new Vector3(1f,   1f,   0f)),
            new CameraShakeNoiseLayer(new Vector3(23f, 21f, 0f), new Vector3(0.3f, 0.3f, 0f))
        };

        [field: SerializeField, Tooltip("Strength over the shake: time 0 is its start, time 1 its end.")]
        public AnimationCurve NoiseFalloff { get; private set; } = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        [field: SerializeField, Tooltip("Multiplies the frequency of every noise layer.")]
        public float ShakeSpeed { get; private set; } = 1f;

        [field: SerializeField, Tooltip("Multiplies the amplitude of every noise layer, in units.")]
        public float ShakeStrength { get; private set; } = 0.2f;

        [field: SerializeField, Tooltip("Length of the shake in seconds.")]
        public float ShakeDuration { get; private set; } = 0.3f;

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// Sum of the noise layers at a time, before falloff and strength: each axis roughly in -amplitude..amplitude.
        /// </summary>
        /// <param name="time">Noise time in seconds, already multiplied by <see cref="ShakeSpeed"/>.</param>
        /// <param name="seed">Offsets into the noise, so different shakes don't look the same.</param>
        public Vector3 GetNoise(float time, Vector3 seed)
        {
            Vector3 noise = Vector3.zero;

            for (int x = 0; x < NoiseLayers.Length; ++x)
            {
                CameraShakeNoiseLayer layer     = NoiseLayers[x];
                float                 layerSeed = x * _LAYER_SEED_STEP;

                noise.x += Sample(time * layer.Frequency.x, seed.x + layerSeed) * layer.Amplitude.x;
                noise.y += Sample(time * layer.Frequency.y, seed.y + layerSeed) * layer.Amplitude.y;
                noise.z += Sample(time * layer.Frequency.z, seed.z + layerSeed) * layer.Amplitude.z;
            }

            return noise;
        }

        #endregion Public Methods

        #region Private Methods

        private static float Sample(float time, float seed)
        {
            return Mathf.PerlinNoise(time, seed) * 2f - 1f;
        }

        #endregion Private Methods
    }
}
