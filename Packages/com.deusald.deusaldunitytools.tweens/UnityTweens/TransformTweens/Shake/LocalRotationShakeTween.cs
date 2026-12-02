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
    /// <summary>Shakes the local rotation, the strength being the biggest turn in degrees around each axis.</summary>
    [PublicAPI]
    public sealed class LocalRotationShakeTween : ShakeTween
    {
        private Quaternion _Base;

        protected override void CaptureBase()
        {
            _Base = Component!.localRotation;
        }

        protected override void ApplyOffset(Vector3 offset)
        {
            Component!.localRotation = _Base * Quaternion.Euler(offset);
        }
    }

    public static partial class TweenExtensions
    {
        public static Tween<Transform, float> TweenShakeLocalRotation(this Transform transform, float duration, Vector3 strength, int vibrato = 10,
                                                                      float randomness = 90f, bool fadeOut = true)
        {
            return new LocalRotationShakeTween().SetupShake(transform, duration, strength, vibrato, randomness, fadeOut);
        }

        public static Tween<Transform, float> TweenShakeLocalRotation(this Transform transform, float duration, float strength, int vibrato = 10,
                                                                      float randomness = 90f, bool fadeOut = true)
        {
            return transform.TweenShakeLocalRotation(duration, Vector3.one * strength, vibrato, randomness, fadeOut);
        }
    }
}
