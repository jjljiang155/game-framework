using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// プレイヤーアクター初期化用データ
    /// </summary>
    [CreateAssetMenu(fileName = "dat_player_actor_setup_pl000.asset", menuName = "SampleGame/Player Actor Setup Data")]
    public class PlayerActorSetupData : ScriptableObject {
        public GameObject cameraGroupPrefab;
        public RuntimeAnimatorController controller;
        public AnimationClip vibrateClip;
        public float angularVelocity = 360.0f;
        public GameObject bulletPrefab;
        public GameObject auraPrefab;
        public ClipActorAction[] actions;
    }
}