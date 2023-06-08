using System;
using System.Collections;
using System.Collections.Generic;
using ActionSequencer;
using GameFramework.Core;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生用のインターフェース
    /// </summary>
    public interface IActorActionResolver {
        /// <summary>再生中か</summary>
        bool IsPlaying { get; }
        
        /// <summary>
        /// ActorActionを再生可能か
        /// </summary>
        bool CheckActionable(IActorAction action);

        /// <summary>
        /// Actionの再生ルーチン
        /// </summary>
        IEnumerator PlayActionRoutine(IActorAction rawAction, object[] args, SequenceController sequenceController, LayeredTime layeredTime, Action onFinishedMotion = null);

        /// <summary>
        /// Actionの停止
        /// </summary>
        void StopAction();
    }
    
    /// <summary>
    /// ActorAction再生制御用クラス基底
    /// </summary>
    public abstract class ActorActionResolver<TAction, TActionClip> : IActorActionResolver
        where TActionClip : class, IActorActionClip
        where TAction : ActorAction<TActionClip> {
        private bool _isPlaying;
        private List<SequenceHandle> _sequenceHandles = new();

        /// <summary>再生中か</summary>
        bool IActorActionResolver.IsPlaying => _isPlaying;
        
        /// <summary>
        /// ActorActionを再生可能か
        /// </summary>
        bool IActorActionResolver.CheckActionable(IActorAction action) {
            return action is TAction;
        }

        /// <summary>
        /// Actionの再生ルーチン
        /// </summary>
        IEnumerator IActorActionResolver.PlayActionRoutine(IActorAction rawAction, object[] args, SequenceController sequenceController, LayeredTime layeredTime, Action onFinishedMotion) {
            if (_isPlaying) {
                ((IActorActionResolver)this).StopAction();
            }
            
            var action = rawAction as TAction;
            if (action == null) {
                yield break;
            }

            _isPlaying = true;

            for (var i = 0; i < rawAction.ClipInfos.Length; i++) {
                var clipInfo = rawAction.ClipInfos[i];
                var actionClip = clipInfo.ActionClip as TActionClip;
                var sequenceClips = clipInfo.SequenceClips;
                
                // ActionClipの再生準備
                yield return PrePlayActionClipRoutineInternal(actionClip, args, layeredTime);

                // Sequenceの再生
                for (var j = 0; j < sequenceClips.Length; j++) {
                    if (sequenceClips[j] == null) {
                        continue;
                    }

                    _sequenceHandles.Add(sequenceController.Play(sequenceClips[j]));
                }

                // ActionClipの再生
                yield return PlayActionClipRoutineInternal(actionClip, args, layeredTime);
                
                // Loop判定
                if (clipInfo.Loop) {
                    i--;
                }
            }

            // Action完了
            onFinishedMotion?.Invoke();

            // Sequence完了待ち
            for (var i = 0; i < _sequenceHandles.Count; i++) {
                yield return _sequenceHandles[i];
            }

            _isPlaying = false;
        }
        
        /// <summary>
        /// アクションの停止
        /// </summary>
        void IActorActionResolver.StopAction(){
            if (!_isPlaying) {
                return;
            }

            StopActionInternal();
        }

        /// <summary>
        /// アクションクリップの事前準備コルーチン
        /// </summary>
        protected virtual IEnumerator PrePlayActionClipRoutineInternal(TActionClip actionClip, object[] args, LayeredTime layerdTime) {
            yield break;
        }

        /// <summary>
        /// アクションクリップの再生コルーチン
        /// </summary>
        protected virtual IEnumerator PlayActionClipRoutineInternal(TActionClip actionClip, object[] args, LayeredTime layeredTime) {
            yield break;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected virtual void StopActionInternal() {
        }
    }
}