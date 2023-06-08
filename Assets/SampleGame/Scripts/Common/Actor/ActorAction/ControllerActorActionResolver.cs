using System.Collections;
using GameFramework.BodySystems;
using GameFramework.Core;
using GameFramework.PlayableSystems;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(AnimatorController)
    /// </summary>
    public class ControllerActorActionResolver : ActorActionResolver<ControllerActorActionClip> {
        private readonly MotionController _motionController;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="motionController">モーション制御に使うMotionController</param>
        public ControllerActorActionResolver(MotionController motionController) {
            _motionController = motionController;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(ControllerActorActionClip actionClip, object[] args, IScope cancelScope, LayeredTime layeredTime) {
            // AnimatorControllerを再生する
            var provider = _motionController.Player.Change(actionClip.controller, actionClip.inBlend);

            // 最後のStateが流れ切るのを待つ
            var controllerPlayable = provider.GetPlayable();
            var enteredLastState = false;
            while (true) {
                var stateInfo = controllerPlayable.GetCurrentAnimatorStateInfo(0);

                // LastStateに入っているか
                if (stateInfo.IsName(actionClip.lastStateName)) {
                    enteredLastState = true;
                    if (stateInfo.normalizedTime >= 1.0f) {
                        break;
                    }
                }
                // 既にLastStateに入った状態から移ったか
                else if (enteredLastState) {
                    break;
                }
                
                yield return null;
            }
        }
    }
}