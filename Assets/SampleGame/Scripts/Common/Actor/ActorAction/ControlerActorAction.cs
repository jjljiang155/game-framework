using System;
using ActionSequencer;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// AnimatorController用のActorAction
    /// </summary>
    [Serializable]
    public class ControllerActorActionClip : IActorActionClip {
        [Tooltip("再生対象のAnimationClip")]
        public RuntimeAnimatorController controller;
        [Tooltip("ブレンド時間")]
        public float inBlend;
        [Tooltip("最後のステート名")]
        public string lastStateName = "Last";
        [Tooltip("同時再生するシーケンスクリップ")]
        public SequenceClip[] sequenceClips;

        SequenceClip[] IActorActionClip.SequenceClips => sequenceClips;
    }
}