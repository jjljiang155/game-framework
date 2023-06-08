using System;
using ActionSequencer;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// CrossFadeコントロールによるActorAction
    /// </summary>
    [Serializable]
    public class CrossFadeStateActorActionClip : IActorActionClip {
        [Tooltip("遷移先のステート名")]
        public string firstStateName = "First";
        [Tooltip("ブレンド時間")]
        public float inBlend = 0.1f;
        [Tooltip("最後のステート名")]
        public string lastStateName = "Last";
        [Tooltip("シーケンスクリップ情報")]
        public SequenceClip[] sequenceClips;
        
        SequenceClip[] IActorActionClip.SequenceClips => sequenceClips;
    }
}