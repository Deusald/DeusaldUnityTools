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
using UnityEngine;

namespace DeusaldUnityTools
{
    /// <summary>
    /// One layer of Perlin noise per axis. Layers add up, so a slow wide layer plus a fast narrow one gives a rumble
    /// with jitter on top.
    /// </summary>
    [Serializable]
    public struct CameraShakeNoiseLayer
    {
        [Tooltip("Noise frequency per axis, in cycles per second at a Shake Speed of 1.")]
        public Vector3 Frequency;

        [Tooltip("Noise amplitude per axis, in units at a Shake Strength of 1. Use 0 on axes that must not move.")]
        public Vector3 Amplitude;

        public CameraShakeNoiseLayer(Vector3 frequency, Vector3 amplitude)
        {
            Frequency = frequency;
            Amplitude = amplitude;
        }
    }
}
