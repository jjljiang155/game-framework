using System;
using ActionSequencer;
using UnityEngine;
using GameFramework.ActorSystems;

namespace SampleGame {
    /// <summary>
    /// 連続再生するアニメーションクリップ用のActorAction
    /// </summary>
    [Serializable]
    public class SequentialClipActorAction : IActorAction {
        /// <summary>
        /// 再生クリップ情報
        /// </summary>
        [Serializable]
        public class ClipInfo {
            [Tooltip("再生対象のAnimationClip")]
            public AnimationClip animationClip;
            [Tooltip("ブレンド時間")]
            public float inBlend;
            [Tooltip("同時再生するシーケンスクリップ")]
            public SequenceClip[] sequenceClips;
        }

        [Tooltip("連続して流すクリップ")]
        public ClipInfo[] clipInfos;
    }
}