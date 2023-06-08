using System.Collections;
using System.Linq;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(Timeline)
    /// </summary>
    public class TimelineActorActionResolver : ActorActionResolver<TimelineActorActionClip> {
        private PlayableDirector _playableDirector;
        private Animator _animator;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="playableDirector">再生に使うPlayableDirector</param>
        /// <param name="animator">再生対象のAnimator</param>
        public TimelineActorActionResolver(PlayableDirector playableDirector, Animator animator) {
            _playableDirector = playableDirector;
            _playableDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
            _animator = animator;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(TimelineActorActionClip actionClip, object[] args, IScope cancelScope, LayeredTime layeredTime) {
            // Timelineを再生する 
            _playableDirector.Play(actionClip.timelineAsset, DirectorWrapMode.Hold);
            
            // 依存の注入
            var binding = actionClip.timelineAsset.outputs.FirstOrDefault(x => x.streamName == actionClip.actorTrackName);
            if (binding.sourceObject != null) {
                _playableDirector.SetGenericBinding(binding.sourceObject, _animator);
            }
            
            // Timelineの完了まで待つ
            while (true) {
                // 再生速度の更新
                SetTimelineSpeed(layeredTime?.TimeScale ?? 1.0f);
                
                // 再生完了チェック
                if (_playableDirector.time >= _playableDirector.duration) {
                    _playableDirector.Stop();
                }
            }
        }

        /// <summary>
        /// PlayableDirectorの再生速度を変更
        /// </summary>
        private void SetTimelineSpeed(float speed) {
            var graph = _playableDirector.playableGraph;
            if (!graph.IsValid()) {
                return;
            }
            
            graph.GetRootPlayable(0).SetSpeed(speed);
        }
    }
}