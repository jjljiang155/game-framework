using System;
using ActionSequencer;
using UnityEngine;
using GameFramework.ActorSystems;
using UnityEngine.Timeline;

namespace SampleGame {
    /// <summary>
    /// アニメーションクリップ用のActorAction
    /// </summary>
    [Serializable]
    public class TimelineActorAction : IActorAction {
        [Tooltip("再生するTimelineAssetの名前")]
        public TimelineAsset timelineAsset;
        [Tooltip("Actorを注入するTrack名")]
        public string actorTrackName = "Owner";
        [Tooltip("シーケンスクリップ情報")]
        public SequenceClip[] sequenceClips;
    }
}