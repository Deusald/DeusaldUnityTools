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
using Random = UnityEngine.Random;

namespace DeusaldUnityTools
{
    /// <summary>
    /// Shakes a transform value around the value it has when the shake starts and returns it there at the end. The tweened value is the progress
    /// of the shake (0 to 1), so the ease type or animation curve shapes how the shake runs through its moves.
    /// </summary>
    [PublicAPI]
    public abstract class ShakeTween : Tween<Transform, float>
    {
        /// <summary>The biggest offset of a shake on each axis.</summary>
        public Vector3 Strength { get; set; } = Vector3.one;

        /// <summary>How many shakes happen per second of the duration.</summary>
        public int Vibrato { get; set; } = 10;

        /// <summary>How far in degrees (0 to 180) each shake may stray from going straight back the way the previous one came.</summary>
        public float Randomness { get; set; } = 90f;

        /// <summary>Whether the shakes get weaker towards the end.</summary>
        public bool FadeOut { get; set; } = true;

        private Vector3[] _Offsets = Array.Empty<Vector3>();

        protected abstract void CaptureBase();
        protected abstract void ApplyOffset(Vector3 offset);

        protected override float CurrentFromComponent()
        {
            return 0f;
        }

        protected override float Lerp(float from, float to, float time)
        {
            return Mathf.LerpUnclamped(from, to, time);
        }

        protected override void ApplyToComponent(float progress)
        {
            ApplyOffset(GetOffset(progress));
        }

        protected override void OnBeforeCapture()
        {
            CaptureBase();
            BuildOffsets();
        }

        private void BuildOffsets()
        {
            int shakes = Mathf.Max(2, Mathf.RoundToInt(Duration * Vibrato));
            _Offsets = new Vector3[shakes + 1];

            Vector3 direction = Random.onUnitSphere;

            for (int x = 1; x < shakes; ++x)
            {
                float   power = FadeOut ? 1f - (float)x / shakes : 1f;
                Vector3 axis  = Vector3.Cross(direction, Random.onUnitSphere);
                if (axis.sqrMagnitude < 0.0001f) axis = Vector3.Cross(direction, Vector3.up);
                if (axis.sqrMagnitude < 0.0001f) axis = Vector3.Cross(direction, Vector3.right);

                direction    = Quaternion.AngleAxis(Random.Range(-Randomness, Randomness), axis.normalized) * -direction;
                _Offsets[x] = Vector3.Scale(direction, Strength) * power;
            }
        }

        private Vector3 GetOffset(float progress)
        {
            if (_Offsets.Length < 2) return Vector3.zero;

            int   shakes = _Offsets.Length - 1;
            float scaled = Mathf.Clamp01(progress) * shakes;
            int   index  = Mathf.Min((int)scaled, shakes - 1);
            return Vector3.LerpUnclamped(_Offsets[index], _Offsets[index + 1], scaled - index);
        }
    }

    public static partial class TweenExtensions
    {
        internal static Tween<Transform, float> SetupShake(this ShakeTween tween, Transform transform, float duration, Vector3 strength, int vibrato,
                                                           float randomness, bool fadeOut)
        {
            tween.Strength   = strength;
            tween.Vibrato    = vibrato;
            tween.Randomness = randomness;
            tween.FadeOut    = fadeOut;
            return tween.SetTarget(transform, 0f, 1f).SetDuration(duration);
        }
    }
}
