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
    [PublicAPI]
    public abstract class LoadingManagerBase<TContext> : MonoBehaviour, ILoadingManager<TContext> where TContext : struct, Enum
    {
        public float     LoadingProgress   { get; private set; }
        public bool      LoadingInProgress { get; private set; }
        public TContext? CurrentContext    { get; private set; }

        public event Action<TContext>? OnLoadingStarted;
        public event Action?           OnLoadingCompleted;

        // A null context in a key means the entry runs for every context
        private readonly Dictionary<(TContext?, LoadingStage), List<Func<UniTask>>> _LoadingTasks      = new();
        private readonly Dictionary<(TContext?, LoadingStage), List<Action>>        _LoadingActions    = new();
        private readonly Dictionary<TContext, List<Func<UniTask>>>                  _AfterLoadingTasks = new();

        public void AddLoadingTask(TContext context, LoadingStage stage, Func<UniTask> task)    => AddEntry(_LoadingTasks, (context, stage), task);
        public void AddLoadingTask(LoadingStage stage, Func<UniTask> task)                      => AddEntry(_LoadingTasks, (null, stage), task);
        public void RemoveLoadingTask(TContext context, LoadingStage stage, Func<UniTask> task) => RemoveEntry(_LoadingTasks, (context, stage), task);
        public void RemoveLoadingTask(LoadingStage stage, Func<UniTask> task)                   => RemoveEntry(_LoadingTasks, (null, stage), task);
        public void AddLoadingAction(TContext context, LoadingStage stage, Action action)       => AddEntry(_LoadingActions, (context, stage), action);
        public void AddLoadingAction(LoadingStage stage, Action action)                         => AddEntry(_LoadingActions, (null, stage), action);
        public void RemoveLoadingAction(TContext context, LoadingStage stage, Action action)    => RemoveEntry(_LoadingActions, (context, stage), action);
        public void RemoveLoadingAction(LoadingStage stage, Action action)                      => RemoveEntry(_LoadingActions, (null, stage), action);
        public void AddAfterLoadingTask(TContext context, Func<UniTask> task)                   => AddEntry(_AfterLoadingTasks, context, task);
        public void RemoveAfterLoadingTask(TContext context, Func<UniTask> task)                => RemoveEntry(_AfterLoadingTasks, context, task);

        public void LoadContext(TContext context)
        {
            LoadContextAsync(context).Forget();
        }

        public async UniTask LoadContextAsync(TContext context)
        {
            if (LoadingInProgress) throw new InvalidOperationException($"Can't load context {context} while another context is loading");
            LoadingInProgress = true;
            LoadingProgress   = 0f;
            OnLoadingStarted?.Invoke(context);
            int finishedStages = 0;

            try
            {
                foreach (LoadingStage stage in LoadingStageOrder.UnloadStages)
                {
                    await ProcessStageAsync(null, stage);
                    if (CurrentContext.HasValue) await ProcessStageAsync(CurrentContext, stage);
                    LoadingProgress = (float)++finishedStages / LoadingStageOrder.StageCount;
                }

                CurrentContext = context;

                foreach (LoadingStage stage in LoadingStageOrder.LoadStages)
                {
                    await ProcessStageAsync(context, stage);
                    await ProcessStageAsync(null,    stage);
                    LoadingProgress = (float)++finishedStages / LoadingStageOrder.StageCount;
                }

                if (_AfterLoadingTasks.TryGetValue(context, out List<Func<UniTask>> afterLoadingTasks))
                {
                    foreach (Func<UniTask> afterLoadingTask in afterLoadingTasks.ToArray()) await afterLoadingTask();
                }
            }
            finally
            {
                LoadingInProgress = false;
            }

            OnLoadingCompleted?.Invoke();
        }

        private async UniTask ProcessStageAsync(TContext? context, LoadingStage stage)
        {
            (TContext?, LoadingStage) key = (context, stage);

            // Copies, so a task or action can add or remove entries while the stage runs
            if (_LoadingTasks.TryGetValue(key, out List<Func<UniTask>> tasks) && tasks.Count > 0)
            {
                await UniTask.WhenAll(tasks.ToArray().Select(task => task()));
            }

            if (_LoadingActions.TryGetValue(key, out List<Action> actions))
            {
                foreach (Action action in actions.ToArray()) action();
            }
        }

        private static void AddEntry<TKey, TValue>(Dictionary<TKey, List<TValue>> entries, TKey key, TValue value)
        {
            if (!entries.TryGetValue(key, out List<TValue> list))
            {
                list = new List<TValue>();
                entries.Add(key, list);
            }

            list.Add(value);
        }

        private static void RemoveEntry<TKey, TValue>(Dictionary<TKey, List<TValue>> entries, TKey key, TValue value)
        {
            if (entries.TryGetValue(key, out List<TValue> list)) list.Remove(value);
        }
    }
}