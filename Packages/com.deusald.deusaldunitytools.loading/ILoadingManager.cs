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
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

namespace DeusaldUnityTools
{
    [PublicAPI]
    public interface ILoadingManager<TContext> where TContext : struct, Enum
    {
        public float     LoadingProgress   { get; }
        public bool      LoadingInProgress { get; }
        public TContext? CurrentContext    { get; }

        public event Action<TContext>? OnLoadingStarted;
        public event Action?           OnLoadingCompleted;

        public void AddLoadingTask(TContext context, LoadingStage stage, Func<UniTask> task);
        public void AddLoadingTask(LoadingStage stage, Func<UniTask> task);

        public void RemoveLoadingTask(TContext context, LoadingStage stage, Func<UniTask> task);
        public void RemoveLoadingTask(LoadingStage stage, Func<UniTask> task);

        public void AddLoadingAction(TContext context, LoadingStage stage, Action action);
        public void AddLoadingAction(LoadingStage stage, Action action);

        public void RemoveLoadingAction(TContext context, LoadingStage stage, Action action);
        public void RemoveLoadingAction(LoadingStage stage, Action action);

        public void AddAfterLoadingTask(TContext context, Func<UniTask> task);
        public void RemoveAfterLoadingTask(TContext context, Func<UniTask> task);

        public void    LoadContext(TContext context);
        public UniTask LoadContextAsync(TContext context);
    }
}