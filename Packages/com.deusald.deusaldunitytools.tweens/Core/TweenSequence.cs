using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

namespace DeusaldUnityTools
{
    [PublicAPI]
    public class TweenSequence
    {
        internal ITweenEngine TweenEngine      { get; set; } = null!;
        internal bool         IsDecommissioned { get; set; }

        /// <summary>Whether the Tween Sequence is still running or waiting to run: false once it has ended, been completed or been canceled.</summary>
        public bool IsActive => !IsDecommissioned;

        private int _CurrentTweenLevel = -1;

        private readonly List<List<Tween>>              _Tweens         = new();
        private readonly Dictionary<float, List<Tween>> _InsertedTweens = new();

        private readonly List<Tween> _WaitingForTweens  = new();
        private readonly List<Tween> _AllInsertedTweens = new();

        internal void Start()
        {
            _WaitingForTweens.Clear();
            _AllInsertedTweens.Clear();
            _CurrentTweenLevel = -1;
            
            foreach (KeyValuePair<float, List<Tween>> pairs in _InsertedTweens)
            {
                foreach (Tween targetTween in pairs.Value)
                {
                    _AllInsertedTweens.Add(targetTween);
                    targetTween.IsPaused = true;
                    _AllInsertedTweens.Add(new FloatTween().SetDuration(pairs.Key).AddOnEndCallback(_ =>
                    {
                        targetTween.IsPaused = false;
                    }));
                }
            }

            foreach (Tween tween in _AllInsertedTweens) TweenEngine.RunTween(tween);
        }

        internal void Update()
        {
            if (IsDecommissioned) return;
            if (_WaitingForTweens.Count != 0 && _WaitingForTweens.Any(t => !t.IsDecommissioned)) return;
            
            if (_Tweens.Count <= _CurrentTweenLevel + 1)
            {
                if (_AllInsertedTweens.Any(t => !t.IsDecommissioned)) return;
                IsDecommissioned = true;
                return;
            }

            ++_CurrentTweenLevel;
            _WaitingForTweens.Clear();
            
            foreach (Tween tween in _Tweens[_CurrentTweenLevel])
            {
                _WaitingForTweens.Add(tween);
                TweenEngine.RunTween(tween);
            }
        }

        public TweenSequence Append(Tween tween)
        {
            _Tweens.Add(new List<Tween> { tween });
            return this;
        }

        public TweenSequence AppendCallback(Action callback)
        {
            _Tweens.Add(new List<Tween>
            {
                new FloatTween().AddOnEndCallback(_ => callback())
            });
            return this;
        }

        public TweenSequence AppendInterval(float time)
        {
            _Tweens.Add(new List<Tween>
            {
                new FloatTween().SetDuration(time)
            });
            return this;
        }

        public TweenSequence Insert(float time, Tween tween)
        {
            if (_InsertedTweens.TryGetValue(time, out List<Tween> tweens)) tweens.Add(tween);
            else _InsertedTweens.Add(time, new List<Tween> { tween });
            return this;
        }

        public TweenSequence InsertCallback(float time, Action callback)
        {
            if (_InsertedTweens.TryGetValue(time, out List<Tween> tweens)) tweens.Add(new FloatTween().AddOnEndCallback(_ => callback()));
            else _InsertedTweens.Add(time, new List<Tween> { new FloatTween().AddOnEndCallback(_ => callback()) });
            return this;
        }

        public TweenSequence Join(Tween tween)
        {
            if (_Tweens.Count == 0) Append(tween);
            else _Tweens[^1].Add(tween);
            return this;
        }

        /// <summary>The complete method will jump the Tween Sequence to its end: every tween that hasn't finished is completed, the appended ones in
        /// their order and the inserted ones by their time, so callbacks are invoked and the last values are applied.</summary>
        public void Complete()
        {
            if (IsDecommissioned) return;
            IsDecommissioned = true;

            for (int x = Math.Max(_CurrentTweenLevel, 0); x < _Tweens.Count; ++x)
            {
                foreach (Tween tween in _Tweens[x]) tween.Complete();
            }

            foreach (KeyValuePair<float, List<Tween>> pair in _InsertedTweens.OrderBy(p => p.Key))
            {
                foreach (Tween tween in pair.Value) tween.Complete();
            }

            // What is left are the timers that would have released the inserted tweens
            foreach (Tween tween in _AllInsertedTweens)
            {
                if (tween.IsActive) tween.Cancel();
            }
        }

        public void Cancel()
        {
            IsDecommissioned = true;
            foreach (Tween tween in _WaitingForTweens) tween.Cancel();
            foreach (Tween tween in _AllInsertedTweens) tween.Cancel();
        }
        
        /// <summary>The await decommission method will return an enumerator that will await the decommission of the Tween Sequence. This can be used in coroutines to wait for the Tween Sequence to finish or be canceled.</summary>
        public IEnumerator AwaitDecommission()
        {
            while (!IsDecommissioned) yield return null;
        }

        /// <summary>The await decommission async method will return an awaitable that will await the decommission of the Tween. This can be used in async methods to wait for the Tween to finish or be canceled.</summary>
        public async Awaitable AwaitDecommissionAsync()
        {
            while (!IsDecommissioned) await Awaitable.NextFrameAsync();
        }
    }
}