using System;
using ActionSequencer;
using UnityEngine;
using GameFramework.ActorSystems;

namespace SampleGame {
    /// <summary>
    /// AnimatorController用のActorAction
    /// </summary>
    [Serializable]
    public class ControllerActorAction : IActorAction {
        [Tooltip("再生対象のAnimatorController")]
        public RuntimeAnimatorController controller;
        [Tooltip("ブレンド時間")]
        public float inBlend;
        [Tooltip("再生完了を表す最後のステート名")]
        public string lastStateName = "Last";
        [Tooltip("同時再生するシーケンスクリップ")]
        public SequenceClip[] sequenceClips;
    }
}