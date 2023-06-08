using System.Collections;
using GameFramework.BodySystems;
using GameFramework.Core;
using GameFramework.PlayableSystems;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(AnimationClip)
    /// </summary>
    public class ClipActorActionResolver : ActorActionResolver<ClipActorActionClip> {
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
        protected override IEnumerator PlayActionRoutineInternal(ClipActorActionClip actionClip, object[] args, IScope cancelScope, LayeredTime layeredTime) {
            // クリップを再生する
            _motionController.Player.Change(actionClip.animationClip, actionClip.inBlend);

            // クリップが流れるのを待つ
            if (layeredTime != null) {
                yield return layeredTime.WaitForSeconds(actionClip.animationClip.length);
            }
            else {
                yield return new WaitForSeconds(actionClip.animationClip.length);
            }
        }
    }
}