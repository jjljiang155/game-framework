using System;
using ActionSequencer;
using UnityEngine;
using UnityEngine.Timeline;

namespace SampleGame {
    /// <summary>
    /// TimelineコントロールによるActorAction
    /// </summary>
    [Serializable]
    public class TimelineActorActionClip : IActorActionClip {
        [Tooltip("再生するTimelineAssetの名前")]
        public TimelineAsset timelineAsset;
        [Tooltip("Actorを注入するTrack名")]
        public string actorTrackName = "Owner";
        [Tooltip("シーケンスクリップ情報")]
        public SequenceClip[] sequenceClips;
        
        SequenceClip[] IActorActionClip.SequenceClips => sequenceClips;
    }
}