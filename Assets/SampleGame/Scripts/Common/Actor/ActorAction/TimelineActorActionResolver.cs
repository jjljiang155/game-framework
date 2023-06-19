using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ActionSequencer;
using GameFramework.ActorSystems;
using UnityEngine;
using UnityEngine.Playables;

namespace SampleGame {
    /// <summary>
    /// ActorAction再生制御用クラス(TimelineAsset)
    /// </summary>
    public class TimelineActorActionResolver : ActorActionResolver<TimelineActorAction> {
        private readonly PlayableDirector _playableDirector;
        private readonly Animator _animator;
        private readonly SequenceController _sequenceController;

        // 再生中のSequenceHandle
        private readonly List<SequenceHandle> _sequenceHandles = new();

        private PlayableBinding _binding;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="playableDirector">Timeline再生用のPlayableDirector</param>
        /// <param name="animator">再生対象のキャラについたAnimator</param>
        public TimelineActorActionResolver(PlayableDirector playableDirector, Animator animator, SequenceController sequenceController) {
            _playableDirector = playableDirector;
            _playableDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
            _animator = animator;
            _sequenceController = sequenceController;
        }

        /// <summary>
        /// アクションの再生コルーチン
        /// </summary>
        protected override IEnumerator PlayActionRoutineInternal(TimelineActorAction action, object[] args) {
            // シーケンス再生
            foreach (var clip in action.sequenceClips) {
                _sequenceHandles.Add(_sequenceController.Play(clip));
            }
            
            // Timelineを再生する 
            _playableDirector.Play(action.timelineAsset, DirectorWrapMode.Hold);
            
            // 依存の注入
            _binding = action.timelineAsset.outputs.FirstOrDefault(x => x.streamName == action.actorTrackName && x.outputTargetType == typeof(Animator));
            if (_binding.sourceObject != null) {
                _playableDirector.SetGenericBinding(_binding.sourceObject, _animator);
            }
            
            // Timelineの完了まで待つ
            while (true) {
                // 再生速度の更新
                SetTimelineSpeed(LayeredTime?.TimeScale ?? 1.0f);
                
                // 再生完了チェック
                if (_playableDirector.time >= _playableDirector.duration) {
                    break;
                }

                yield return null;
            }

            // 停止する
            _playableDirector.Stop();
            
            // 注入した依存を戻す
            if (_binding.sourceObject != null) {
                _playableDirector.ClearGenericBinding(_binding.sourceObject);
            }
        }

        /// <summary>
        /// キャンセル処理
        /// </summary>
        protected override void CancelActionInternal() {
            if (_playableDirector.state == PlayState.Playing) {
                _playableDirector.Stop();
            }

            if (_binding.sourceObject != null) {
                _playableDirector.ClearGenericBinding(_binding.sourceObject);
            }
            
            foreach (var handle in _sequenceHandles) {
                _sequenceController.Stop(handle);
            }
            
            _sequenceHandles.Clear();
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