using GameFramework.Core;
using GameFramework.ActorSystems;
using UniRx;
using UnityEngine.InputSystem;

namespace SampleGame.ModelViewer {
    /// <summary>
    /// PreviewActor制御用のPresenter
    /// </summary>
    public class PreviewActorPresenter : ActorEntityLogic {
        private PreviewActorModel _model;
        private PreviewActor _actor;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PreviewActorPresenter(PreviewActorModel model, PreviewActor actor) {
            _model = model;
            _actor = actor;
        }

        /// <summary>
        /// アクティブ時処理
        /// </summary>
        protected override void ActivateInternal(IScope scope) {
            base.ActivateInternal(scope);

            // モーションの切り替え
            _model.CurrentAnimationClip
                .TakeUntil(scope)
                .Subscribe(clip => { _actor.ChangeMotion(clip); });
            _model.CurrentAdditiveAnimationClip
                .TakeUntil(scope)
                .Subscribe(clip => { _actor.ChangeAdditiveMotion(clip); });

            // アバターの切り替え
            _model.CurrentMeshAvatars
                .ObserveAdd()
                .TakeUntil(scope)
                .Subscribe(pair => { _actor.ChangeMeshAvatar(pair.Key, pair.Value); });
            _model.CurrentMeshAvatars
                .ObserveRemove()
                .TakeUntil(scope)
                .Subscribe(pair => { _actor.ChangeMeshAvatar(pair.Key, null); });
            _model.CurrentMeshAvatars
                .ObserveReplace()
                .TakeUntil(scope)
                .Subscribe(pair => { _actor.ChangeMeshAvatar(pair.Key, pair.NewValue); });

            foreach (var pair in _model.CurrentMeshAvatars) {
                _actor.ChangeMeshAvatar(pair.Key, pair.Value);
            }
        }

        /// <summary>
        /// 更新処理
        /// </summary>
        protected override void UpdateInternal() {
            base.UpdateInternal();

            // モーションの再適用
            if (Keyboard.current[Key.Space].wasPressedThisFrame) {
                _actor.ChangeMotion(_model.CurrentAnimationClip.Value);
            }
            
            // モーションのIndex更新
            if (Keyboard.current[Key.UpArrow].wasPressedThisFrame) {
                _model.ChangeClip((_model.CurrentAnimationClipIndex - 1 + _model.AnimationClipCount) % _model.AnimationClipCount);
            }
            if (Keyboard.current[Key.DownArrow].wasPressedThisFrame) {
                _model.ChangeClip((_model.CurrentAnimationClipIndex + 1) % _model.AnimationClipCount);
            }
        }
    }
}