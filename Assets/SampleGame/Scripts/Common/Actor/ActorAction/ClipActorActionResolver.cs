using System.Collections;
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

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="motionController">モーション制御に使うMotionController</param>
        public ClipActorActionResolver(MotionController motionController) {
            _motionController = motionController;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(ClipActorAction actionClip, object[] args) {
            // クリップを再生する
            _motionController.Player.Change(actionClip.animationClip, actionClip.inBlend);

            // クリップが流れるのを待つ
            if (LayeredTime != null) {
                yield return LayeredTime.WaitForSeconds(actionClip.animationClip.length);
            }
            else {
                yield return new WaitForSeconds(actionClip.animationClip.length);
            }
        }
    }
}