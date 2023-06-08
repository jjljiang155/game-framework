using System;
using ActionSequencer;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// モーションがないActorAction
    /// </summary>
    [Serializable]
    public class EmptyActorActionClip : IActorActionClip {
        [Tooltip("同時再生するシーケンスクリップ")]
        public SequenceClip[] sequenceClips;

        SequenceClip[] IActorActionClip.SequenceClips => sequenceClips;
    }
}