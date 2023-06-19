using System.Collections;
using System.Collections.Generic;
using ActionSequencer;
using GameFramework.BodySystems;
using GameFramework.ActorSystems;
using GameFramework.PlayableSystems;
using GameFramework.Core;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(AnimationClip)
    /// </summary>
    public class ClipActorActionResolver : ActorActionResolver<ClipActorAction> {
        private readonly MotionController _motionController;
        private readonly SequenceController _sequenceController;

        // 再生中のSequenceHandle
        private List<SequenceHandle> _sequenceHandles = new();

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="motionController">モーション制御に使うMotionController</param>
        /// <param name="sequenceController">SequenceClip再生用Controller</param>
        public ClipActorActionResolver(MotionController motionController, SequenceController sequenceController) {
            _motionController = motionController;
            _sequenceController = sequenceController;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(ClipActorAction actionClip, object[] args) {
            // クリップを再生する
            _motionController.Player.Change(actionClip.animationClip, actionClip.inBlend);

            // シーケンス再生
            foreach (var clip in actionClip.sequenceClips) {
                _sequenceHandles.Add(_sequenceController.Play(clip));
            }

            // クリップが流れるのを待つ
            if (LayeredTime != null) {
                yield return LayeredTime.WaitForSeconds(actionClip.animationClip.length);
            }
            else {
                yield return new WaitForSeconds(actionClip.animationClip.length);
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
    }
}