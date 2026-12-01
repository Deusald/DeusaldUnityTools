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
    /// Shakes the transform it is on, usually the camera or its parent, by offsetting its local position.
    /// </summary>
    /// <description>
    /// The offset is removed and recomputed every LateUpdate, so the transform can still be moved by other code
    /// (e.g. a camera follow) while it shakes. A new shake replaces the running one.
    /// </description>
    [PublicAPI]
    public class CameraShake : MonoBehaviour
    {
        #region Variables

        [SerializeField] private CameraShakeSettings? _LightShake  = null;
        [SerializeField] private CameraShakeSettings? _MediumShake = null;
        [SerializeField] private CameraShakeSettings? _HeavyShake  = null;

        [SerializeField, Tooltip("Keep shaking while the game is paused with Time.timeScale = 0.")]
        private bool _UseUnscaledTime = false;

        private CameraShakeSettings? _CurrentSettings;
        private Vector3              _NoiseOffset;
        private Vector3              _Seed;
        private float                _ShakeStartTime;

        #endregion Variables

        #region Properties

        public bool IsShaking => _CurrentSettings != null;

        private float _CurrentTime => _UseUnscaledTime ? Time.unscaledTime : Time.time;

        #endregion Properties

        #region Init Methods

        private void LateUpdate()
        {
            Transform cachedTransform = transform;

            cachedTransform.localPosition -= _NoiseOffset;
            _NoiseOffset                  =  _CurrentSettings != null ? ProcessShake(_CurrentSettings) : Vector3.zero;
            cachedTransform.localPosition += _NoiseOffset;
        }

        private void OnDisable()
        {
            transform.localPosition -= _NoiseOffset;
            _NoiseOffset            =  Vector3.zero;
            _CurrentSettings        =  null;
        }

        #endregion Init Methods

        #region Public Methods

        [ContextMenu("Light Shake")]
        public void LightShake()
        {
            Shake(CameraShakeType.Light);
        }

        [ContextMenu("Medium Shake")]
        public void MediumShake()
        {
            Shake(CameraShakeType.Medium);
        }

        [ContextMenu("Heavy Shake")]
        public void HeavyShake()
        {
            Shake(CameraShakeType.Heavy);
        }

        /// <summary>
        /// Starts the preset assigned in the inspector for this shake type.
        /// </summary>
        public void Shake(CameraShakeType cameraShakeType)
        {
            CameraShakeSettings? settings = cameraShakeType switch
            {
                CameraShakeType.Light  => _LightShake,
                CameraShakeType.Medium => _MediumShake,
                CameraShakeType.Heavy  => _HeavyShake,
                _                      => null
            };

            if (settings == null)
            {
                Debug.LogWarning($"{name}: no {cameraShakeType} camera shake settings are assigned.", this);
                return;
            }

            Shake(settings);
        }

        /// <summary>
        /// Starts a shake with any settings, replacing the running one.
        /// </summary>
        public void Shake(CameraShakeSettings cameraShakeSettings)
        {
            _CurrentSettings = cameraShakeSettings;
            _ShakeStartTime  = _CurrentTime;
            _Seed            = new Vector3(Random.Range(0f, 1000f), Random.Range(0f, 1000f), Random.Range(0f, 1000f));
        }

        /// <summary>
        /// Stops the running shake. The transform is back in place after the next LateUpdate.
        /// </summary>
        public void StopShake()
        {
            _CurrentSettings = null;
        }

        #endregion Public Methods

        #region Private Methods

        private Vector3 ProcessShake(CameraShakeSettings settings)
        {
            float elapsed  = _CurrentTime - _ShakeStartTime;
            float progress = settings.ShakeDuration > 0f ? elapsed / settings.ShakeDuration : 1f;

            if (progress >= 1f)
            {
                _CurrentSettings = null;
                return Vector3.zero;
            }

            float strength = settings.NoiseFalloff.Evaluate(progress) * settings.ShakeStrength;
            return settings.GetNoise(elapsed * settings.ShakeSpeed, _Seed) * strength;
        }

        #endregion Private Methods
    }
}
