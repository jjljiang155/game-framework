using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// プレイヤーアクター初期化用データ
    /// </summary>
    [CreateAssetMenu(fileName = "dat_player_actor_setup_pl000.asset", menuName = "SampleGame/Player Actor Setup Data")]
    public class PlayerActorSetupData : ScriptableObject {
        [Tooltip("ユニークカメラ登録用のGroupPrefab")]
        public GameObject cameraGroupPrefab;
        [Tooltip("基礎となるAnimatorController")]
        public RuntimeAnimatorController controller;
        [Tooltip("加算ダメージ用のAnimationClip")]
        public AnimationClip vibrateClip;
        [Tooltip("汎用アクションリスト")]
        public GeneralActorAction[] generalActions;
        [Tooltip("角速度")]
        public float angularVelocity = 360.0f;
        [Tooltip("テスト用の弾Prefab")]
        public GameObject bulletPrefab;
        [Tooltip("テスト用のオーラPrefab")]
        public GameObject auraPrefab;
    }
}