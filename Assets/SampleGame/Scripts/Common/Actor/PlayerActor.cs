using System;
using System.Collections;
using System.Threading;
using ActionSequencer;
using Cysharp.Threading.Tasks;
using GameFramework.BodySystems;
using GameFramework.Core;
using GameFramework.CoroutineSystems;
using GameFramework.ActorSystems;
using GameFramework.PlayableSystems;
using UniRx;
using UnityEngine;
using UnityEngine.Playables;

namespace SampleGame {
    /// <summary>
    /// プレイヤー制御用アクター
    /// </summary>
    public class PlayerActor : Actor {
        // 行動キャンセル判定用トークン
        private CancellationTokenSource _actionTokenSource = new();
        // コルーチン実行用
        private CoroutineRunner _coroutineRunner;
        // シーケンス再生用
        private SequenceController _sequenceController;
        // AnimatorController制御用
        private AnimatorControllerPlayableProvider _basePlayableProvider;
        // Timeline再生用
        private PlayableDirector _playableDirector;
        // Animator
        private Animator _animator;
        // 現在のステータス名
        private string _currentStatus = "";
        // ステータスリスナー
        private StatusEventListener _statusEventListener;
        // モーション制御クラス
        private MotionController _motionController;
        // アクション制御クラス
        private ActorActionPlayer _actionPlayer;

        // 移動制御用
        private MoveController _moveController;
        
        // 外部参照用のSequenceController
        public IReadOnlySequenceController SequenceController => _sequenceController;
        
        // データ
        private PlayerActorSetupData Data { get; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PlayerActor(Body body, PlayerActorSetupData setupData)
            : base(body) {
            Data = setupData;
            _statusEventListener = body.GetComponent<StatusEventListener>();
            _playableDirector = body.GetComponent<PlayableDirector>();
            _animator = body.GetComponent<Animator>();
            _motionController = body.GetController<MotionController>();
            _coroutineRunner = new CoroutineRunner();
            _sequenceController = new SequenceController();
            _moveController = new MoveController(body.Transform, setupData.angularVelocity,
                rate => { _basePlayableProvider.GetPlayable().SetFloat("speed", rate); });
        }

        /// <summary>
        /// 死亡状態の設定
        /// </summary>
        public void SetDeath(bool death) {
            CancelAction();
            _basePlayableProvider.GetPlayable().SetBool("death", death);
        }

        /// <summary>
        /// 指定方向への移動
        /// </summary>
        public void Move(Vector3 direction) {
            _moveController.Move(direction);
        }

        /// <summary>
        /// ジャンプ
        /// </summary>
        public void Jump() {
            if (_currentStatus != "Idle" && _currentStatus != "Run") {
                return;
            }

            _basePlayableProvider.GetPlayable().SetTrigger("onJump");
        }

        /// <summary>
        /// 攻撃アクションの再生
        /// </summary>
        public async UniTask PlayActionAsync(int index, CancellationToken ct) {
            ct.ThrowIfCancellationRequested();

            if (index < 0 || index >= Data.generalActions.Length) {
                Debug.LogWarning($"Invalid action index. [{index}]");
                return;
            }

            IEnumerator Routine() {
                var handle = _actionPlayer.Play(Data.generalActions[index].GetAction(), ChangeDefaultMotion);
                yield return handle;
            }

            await ExecuteActionAsync(Routine(), () => {
            }, ct);
        }

        /// <summary>
        /// ダメージの再生
        /// </summary>
        public async UniTask DamageAsync(int damageIndex, CancellationToken ct) {
            ct.ThrowIfCancellationRequested();
            
            await ExecuteActionAsync(PlayDamageRoutine(damageIndex), null, ct);
        }

        /// <summary>
        /// 振動の再生
        /// </summary>
        public void Vibrate() {
            _motionController.Player.Change(1, new AnimationClipPlayableProvider(Data.vibrateClip, true), 0.2f);
        }

        /// <summary>
        /// 行動キャンセル
        /// </summary>
        public void CancelAction() {
            _actionTokenSource.Cancel();
            _actionTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// アクティブ時処理
        /// </summary>
        protected override void ActivateInternal(IScope scope) {
            // 基本モーションの設定
            _basePlayableProvider = _motionController.Player.Change(Data.controller, 0.0f, false);
            
            // 加算モーションレイヤーの追加
            _motionController.Player.BuildAdditionalLayers(new [] {
                new MotionPlayer.LayerSettings {
                    additive = true
                }
            });
            
            // ActionPlayer初期化
            _actionPlayer = new ActorActionPlayer(Body.LayeredTime);
            _actionPlayer.AddResolver(new ClipActorActionResolver(_motionController, _sequenceController));
            _actionPlayer.AddResolver(new SequentialClipActorActionResolver(_motionController, _sequenceController));
            _actionPlayer.AddResolver(new ControllerActorActionResolver(_motionController, _sequenceController));
            _actionPlayer.AddResolver(new TimelineActorActionResolver(_playableDirector, _animator, _sequenceController));
            
            // Status変化の監視
            _statusEventListener.EnterSubject
                .TakeUntil(scope)
                .Subscribe(x => { _currentStatus = x; });
        }

        /// <summary>
        /// 非アクティブ時処理
        /// </summary>
        protected override void DeactivateInternal() {
            _motionController.Player.ResetAdditionalLayers();
            _actionPlayer.Dispose();
        }

        /// <summary>
        /// 更新処理
        /// </summary>
        protected override void UpdateInternal() {
            var deltaTime = Body.LayeredTime.DeltaTime;
            
            _coroutineRunner.Update();
            _actionPlayer.Update();
            _moveController.Update(deltaTime);
            _sequenceController.Update(deltaTime);
        }

        /// <summary>
        /// 廃棄時処理
        /// </summary>
        protected override void DisposeInternal() {
            CancelAction();
            
            _coroutineRunner.Dispose();
            _moveController.Dispose();
            _sequenceController.Dispose();
            _coroutineRunner = null;
            _moveController = null;
            _sequenceController = null;
        }

        /// <summary>
        /// デフォルトモーションに変更
        /// </summary>
        private void ChangeDefaultMotion() {
            _motionController.Player.Change(_basePlayableProvider, 0.1f);
        }

        /// <summary>
        /// アクションの実行
        /// </summary>
        private async UniTask ExecuteActionAsync(IEnumerator enumerator, Action onCancel, CancellationToken ct) {
            CancelAction();
            
            // Tokenのマージ
            ct = CancellationTokenSource.CreateLinkedTokenSource(ct, _actionTokenSource.Token).Token;
            
            // キャンセル時処理登録
            var handle = ct.Register(() => {
                onCancel?.Invoke();
            });

            await using (handle) {
                // コルーチンの実行
                await _coroutineRunner.StartCoroutineAsync(enumerator, ct);
            }
        }

        /// <summary>
        /// ダメージの再生
        /// </summary>
        private IEnumerator PlayDamageRoutine(int damageIndex) {
            // ダメージモーション再生
            SetDamageTrigger(damageIndex);
            // 遷移を待つ
            yield return null;
            // 待機に戻るまで待つ
            yield return WaitStatusRoutine("Idle");
        }

        /// <summary>
        /// ダメージトリガー発生
        /// </summary>
        private void SetDamageTrigger(int damageIndex) {
            var playable = _basePlayableProvider.GetPlayable();
            playable.SetInteger("damageIndex", damageIndex);
            playable.SetTrigger("onDamage");
        }

        /// <summary>
        /// 特定ステータスになるまで待つ
        /// </summary>
        private IEnumerator WaitStatusRoutine(string statusName) {
            while (statusName != _currentStatus) {
                yield return null;
            }
        }

        /// <summary>
        /// 特定ステータスで特定サイクル数に到達するまで待つ
        /// </summary>
        private IEnumerator WaitCycleRoutine(string statusName, int cycleCount, IScope cancelScope) {
            yield return _statusEventListener.CycleSubject
                .Where(x => x.Item1 == statusName && x.Item2 >= cycleCount)
                .First()
                .StartAsEnumerator(cancelScope);
        }
    }
}