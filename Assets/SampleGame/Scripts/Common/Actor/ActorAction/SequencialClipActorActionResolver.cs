using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ActionSequencer;
using GameFramework.BodySystems;
using GameFramework.ActorSystems;
using GameFramework.PlayableSystems;
using GameFramework.Core;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(連続AnimationClip)
    /// </summary>
    public class SequentialClipActorActionResolver : ActorActionResolver<SequentialClipActorAction> {
        private readonly MotionController _motionController;
        private readonly SequenceController _sequenceController;

        // 再生中のSequenceHandle
        private readonly List<SequenceHandle> _sequenceHandles = new();
        
        // 現在のLoopIndex
        private int _loopIndex;
        // 進行されているLoopIndex
        private int _nextLoopIndex;
        // LoopClipの総数
        private int _loopCount;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="motionController">モーション制御に使うMotionController</param>
        /// <param name="sequenceController">SequenceClip再生用Controller</param>
        public SequentialClipActorActionResolver(MotionController motionController, SequenceController sequenceController) {
            _motionController = motionController;
            _sequenceController = sequenceController;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(SequentialClipActorAction action, object[] args) {
            // Clipの再生
            IEnumerator PlayClipRoutine(SequentialClipActorAction.ClipInfo clipInfo) {
                // クリップを再生する
                _motionController.Player.Change(clipInfo.animationClip, clipInfo.inBlend);

                // シーケンス再生
                foreach (var clip in clipInfo.sequenceClips) {
                    _sequenceHandles.Add(_sequenceController.Play(clip));
                }
                
                // AnimationClipがなければ何もしない
                if (clipInfo.animationClip == null) {
                    yield break;
                }
                
                // Loop
                if (clipInfo.animationClip.isLooping) {
                    // 現在のLoopIndexを更新
                    _loopIndex++;
                    // 進行されるのを待つ
                    while (_nextLoopIndex < _loopIndex) {
                        yield return null;
                    }
                }
                // OneShot
                else {
                    // クリップが流れるのを待つ
                    if (LayeredTime != null) {
                        yield return LayeredTime.WaitForSeconds(clipInfo.animationClip.length);
                    }
                    else {
                        yield return new WaitForSeconds(clipInfo.animationClip.length);
                    }
                }
            }

            _loopIndex = -1;
            _nextLoopIndex = -1;

            // LoopClipの総数を取得
            _loopCount = action.clipInfos.Count(x => x.animationClip != null && x.animationClip.isLooping);

            foreach (var info in action.clipInfos) {
                yield return PlayClipRoutine(info);
            }

            _sequenceHandles.Clear();
        }

        /// <summary>
        /// キャンセル処理
        /// </summary>
        protected override void CancelActionInternal() {
            foreach (var handle in _sequenceHandles) {
                _sequenceController.Stop(handle);
            }

            _sequenceHandles.Clear();
        }

        /// <summary>
        /// アクションの遷移
        /// </summary>
        protected override bool NextActionInternal(object[] args) {
            if (_nextLoopIndex + 1 >= _loopCount) {
                return false;
            }
            
            _nextLoopIndex++;
            return true;
        }
    }
}