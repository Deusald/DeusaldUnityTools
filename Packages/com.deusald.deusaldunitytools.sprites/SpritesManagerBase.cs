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
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;

namespace DeusaldUnityTools
{
    [PublicAPI]
    public abstract class SpritesManagerBase : MonoBehaviour
    {
        [SerializeField] private string _AtlasAddressPrefix = "SpriteAtlases/";

        private readonly Dictionary<string, SpriteAtlas>                        _LoadedSpriteAtlases  = new();
        private readonly Dictionary<string, AsyncOperationHandle<SpriteAtlas>>  _SpriteAtlasHandles   = new();
        private readonly Dictionary<string, UniTask<SpriteAtlas>>               _LoadingSpriteAtlases = new();
        private readonly Queue<(string AtlasTag, Action<SpriteAtlas> Callback)> _EarlyRequests        = new();

        private bool _EarlyRequestsOpened = true;

        protected virtual void OnEnable()
        {
            SpriteAtlasManager.atlasRequested += OnSpriteAtlasRequested;
        }

        protected virtual void OnDisable()
        {
            SpriteAtlasManager.atlasRequested -= OnSpriteAtlasRequested;
        }

        protected virtual void OnDestroy()
        {
            // Leaving play mode can shut Addressables down first, which invalidates the handles
            foreach (AsyncOperationHandle<SpriteAtlas> handle in _SpriteAtlasHandles.Values)
            {
                if (handle.IsValid()) Addressables.Release(handle);
            }
            _SpriteAtlasHandles.Clear();
            _LoadedSpriteAtlases.Clear();
        }

        public bool TryGetSpriteAtlas(string atlasTag, out SpriteAtlas? spriteAtlas)
        {
            return _LoadedSpriteAtlases.TryGetValue(atlasTag, out spriteAtlas);
        }

        // Loading an atlas that is already loading joins that load instead of starting a second one
        public UniTask<SpriteAtlas> LoadSpriteAtlasAsync(string atlasTag)
        {
            if (_LoadedSpriteAtlases.TryGetValue(atlasTag, out SpriteAtlas spriteAtlas)) return UniTask.FromResult(spriteAtlas);
            if (_LoadingSpriteAtlases.TryGetValue(atlasTag, out UniTask<SpriteAtlas> loading)) return loading;
            UniTask<SpriteAtlas> load = InnerLoadSpriteAtlasAsync(atlasTag).Preserve();
            if (load.Status == UniTaskStatus.Pending) _LoadingSpriteAtlases[atlasTag] = load;
            return load;
        }

        public void UnloadSpriteAtlas(string atlasTag)
        {
            if (!_SpriteAtlasHandles.Remove(atlasTag, out AsyncOperationHandle<SpriteAtlas> handle)) return;
            _LoadedSpriteAtlases.Remove(atlasTag);
            if (handle.IsValid()) Addressables.Release(handle);
        }

        // Answers the atlas requests queued before the atlases were loaded. Call it once the atlases needed at startup are loaded;
        // from then on, a request for an atlas that isn't loaded or loading is an error (outside the editor)
        public void CloseEarlyRequests()
        {
            _EarlyRequestsOpened = false;
            while (_EarlyRequests.Count != 0)
            {
                (string atlasTag, Action<SpriteAtlas> callback) = _EarlyRequests.Dequeue();
                if (!TryAnswerRequest(atlasTag, callback))
                {
                    Debug.LogError($"Sprite atlas {atlasTag} was requested early but wasn't loaded");
                }
            }
        }

        // Override to use a different address scheme
        protected virtual string GetSpriteAtlasAddress(string atlasTag)
        {
            return _AtlasAddressPrefix + atlasTag;
        }

        private async UniTask<SpriteAtlas> InnerLoadSpriteAtlasAsync(string atlasTag)
        {
            AsyncOperationHandle<SpriteAtlas> handle = Addressables.LoadAssetAsync<SpriteAtlas>(GetSpriteAtlasAddress(atlasTag));
            try
            {
                SpriteAtlas spriteAtlas = await handle.ToUniTask();
                _SpriteAtlasHandles[atlasTag]  = handle;
                _LoadedSpriteAtlases[atlasTag] = spriteAtlas;
                return spriteAtlas;
            }
            catch
            {
                if (handle.IsValid()) Addressables.Release(handle);
                throw;
            }
            finally
            {
                _LoadingSpriteAtlases.Remove(atlasTag);
            }
        }

        private void OnSpriteAtlasRequested(string atlasTag, Action<SpriteAtlas> callback)
        {
            if (TryAnswerRequest(atlasTag, callback)) return;

            // The editor requests atlases even when nothing loaded them, so they are loaded on the fly
            if (Application.isEditor)
            {
                AnswerRequestAsync(atlasTag, callback).Forget();
                return;
            }

            // Atlases referenced from Resources can be requested before they could be loaded
            if (_EarlyRequestsOpened)
            {
                _EarlyRequests.Enqueue((atlasTag, callback));
                return;
            }

            Debug.LogError($"Sprite atlas {atlasTag} was requested but isn't loaded");
        }

        // Answers right away for a loaded atlas, or when the load ends for one still loading
        private bool TryAnswerRequest(string atlasTag, Action<SpriteAtlas> callback)
        {
            if (_LoadedSpriteAtlases.TryGetValue(atlasTag, out SpriteAtlas spriteAtlas))
            {
                callback(spriteAtlas);
                return true;
            }

            if (!_LoadingSpriteAtlases.ContainsKey(atlasTag)) return false;
            AnswerRequestAsync(atlasTag, callback).Forget();
            return true;
        }

        private async UniTaskVoid AnswerRequestAsync(string atlasTag, Action<SpriteAtlas> callback)
        {
            callback(await LoadSpriteAtlasAsync(atlasTag));
        }
    }
}