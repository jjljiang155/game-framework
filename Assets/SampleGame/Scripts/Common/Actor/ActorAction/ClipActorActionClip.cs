using System;
using ActionSequencer;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// アニメーションクリップ用のActorAction
    /// </summary>
    [Serializable]
    public class ClipActorActionClip : IActorActionClip {
        [Tooltip("再生対象のAnimationClip")]
        public AnimationClip animationClip;
        [Tooltip("ブレンド時間")]
        public float inBlend;
        [Tooltip("同時再生するシーケンスクリップ")]
        public SequenceClip[] sequenceClips;

        SequenceClip[] IActorActionClip.SequenceClips => sequenceClips;
    }
}