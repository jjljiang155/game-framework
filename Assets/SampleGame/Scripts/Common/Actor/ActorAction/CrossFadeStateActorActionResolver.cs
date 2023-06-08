using System.Collections;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(CrossFadeState)
    /// </summary>
    public class CrossFadeStateActorActionResolver : ActorActionResolver<CrossFadeStateActorActionClip> {
        private AnimatorControllerPlayable _playable;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="playable">AnimatorControllerを制御しているPlayable</param>
        public CrossFadeStateActorActionResolver(AnimatorControllerPlayable playable) {
            _playable = playable;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(CrossFadeStateActorActionClip actionClip, object[] args, IScope cancelScope, LayeredTime layeredTime) {
            if (!_playable.IsValid()) {
                Debug.LogWarning("Invalid trigger state actor action playable.");
                yield break;
            }
            
            // ステートに移動する
            _playable.CrossFade(actionClip.firstStateName, actionClip.inBlend);

            // 最後のStateが流れ切るのを待つ
            var enteredLastState = false;
            while (true) {
                var stateInfo = _playable.GetCurrentAnimatorStateInfo(0);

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