using System;
using ActionSequencer;
using UnityEngine;
using GameFramework.ActorSystems;

namespace SampleGame {
    /// <summary>
    /// アニメーションクリップ用のActorAction
    /// </summary>
    [Serializable]
    public class ClipActorAction : IActorAction {
        [Tooltip("再生対象のAnimationClip")]
        public AnimationClip animationClip;
        [Tooltip("ブレンド時間")]
        public float inBlend;
        [Tooltip("同時再生するシーケンスクリップ")]
        public SequenceClip[] sequenceClips;
    }
}