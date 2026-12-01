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
using System.Linq;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Audio;

namespace DeusaldUnityTools
{
    [PublicAPI]
    public abstract class AudioManagerBase : MonoBehaviour
    {
        [SerializeField] private PooledAudioSource _PooledAudioSourcePrefab = null!;
        [SerializeField] private AudioMixerGroup   _SoundMixerGroup         = null!;
        [SerializeField] private AudioMixerGroup   _MusicMixerGroup         = null!;

        private readonly Dictionary<CancellationTokenSource, PooledAudioSource> _ActivePooledAudioSources = new();
        private readonly Dictionary<AudioAsset, CancellationTokenSource?>       _SingleHandles            = new();
        private readonly Dictionary<AudioAsset, float>                          _LastPlayedTimes          = new();

        // Abstract so the pool can come from anywhere, e.g. injected by your DI container
        protected abstract IPoolManager PoolManager { get; }

        protected virtual void OnDestroy()
        {
            StopAll();
        }

        public CancellationTokenSource? Play(AudioAsset audioAsset, Vector3 sourcePosition = default)
        {
            if (!CanBePlayed(audioAsset)) return null;
            PooledAudioSource pooledAudioSource = PoolManager.GetFromPool(_PooledAudioSourcePrefab, transform);
            AudioSource       audioSource       = pooledAudioSource.AudioSource;
            audioSource.gameObject.name       = audioAsset.name;
            audioSource.transform.position    = sourcePosition;
            audioSource.volume                = audioAsset.GetRandomVolume();
            audioSource.pitch                 = audioAsset.GetRandomPitch();
            audioSource.outputAudioMixerGroup = audioAsset.Channel == AudioChannel.Sound ? _SoundMixerGroup : _MusicMixerGroup;
            audioSource.bypassEffects         = audioAsset.BypassEffects;
            audioSource.bypassListenerEffects = audioAsset.BypassEffects;
            audioSource.bypassReverbZones     = audioAsset.BypassEffects;
            _LastPlayedTimes[audioAsset]      = Time.unscaledTime;
            CancellationTokenSource cancellationTokenSource = new();
            PlayAsync(audioAsset, pooledAudioSource, cancellationTokenSource);
            return cancellationTokenSource;
        }

        public CancellationTokenSource? PlaySingle(AudioAsset audioAsset, Vector3 sourcePosition = default)
        {
            if (!CanBePlayed(audioAsset)) return null;
            if (_SingleHandles.TryGetValue(audioAsset, out CancellationTokenSource? oldCancellationTokenSource))
            {
                oldCancellationTokenSource?.Cancel();
            }

            CancellationTokenSource? cancellationTokenSource = Play(audioAsset, sourcePosition);
            _SingleHandles[audioAsset] = cancellationTokenSource;
            return cancellationTokenSource;
        }

        public bool CanBePlayed(AudioAsset audioAsset)
        {
            if (audioAsset == null || !audioAsset.HasClips) return false;
            return !_LastPlayedTimes.TryGetValue(audioAsset, out float lastPlayedTime)
                || lastPlayedTime + audioAsset.MinInterval <= Time.unscaledTime;
        }

        public void StopAll()
        {
            foreach (CancellationTokenSource token in _ActivePooledAudioSources.Keys.ToArray()) token.Cancel();
        }

        private async void PlayAsync(AudioAsset audioAsset, PooledAudioSource pooledAudioSource, CancellationTokenSource cancellationTokenSource)
        {
            _ActivePooledAudioSources.Add(cancellationTokenSource, pooledAudioSource);
            try
            {
                AudioSource audioSource = pooledAudioSource.AudioSource;
                do
                {
                    audioSource.clip = audioAsset.GetRandomAudioClip();
                    audioSource.Play();
                    while (audioSource.isPlaying) await Awaitable.NextFrameAsync(cancellationTokenSource.Token);
                } while (audioAsset.IsLooped && !cancellationTokenSource.IsCancellationRequested);
            }
            catch (OperationCanceledException) { }
            finally
            {
                _ActivePooledAudioSources.Remove(cancellationTokenSource);
                if (_SingleHandles.TryGetValue(audioAsset, out CancellationTokenSource? singleHandle) && singleHandle == cancellationTokenSource)
                {
                    _SingleHandles.Remove(audioAsset);
                }

                if (pooledAudioSource != null) PoolManager.ReturnToPool(pooledAudioSource);
            }
        }
    }
}