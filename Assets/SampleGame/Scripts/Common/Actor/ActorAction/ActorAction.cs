using System;
using System.Linq;
using ActionSequencer;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// アクター用のアクションインターフェース
    /// </summary>
    public interface IActorAction {
        /// <summary>
        /// アクションClipに関する情報のインターフェース
        /// </summary>
        interface IClipInfo {
            IActorActionClip ActionClip { get; }
            SequenceClip[] SequenceClips { get; }
            bool Loop { get; }
        }
        
        /// <summary>アクションClipの情報リスト</summary>
        IClipInfo[] ClipInfos { get; }
    }
    
    /// <summary>
    /// アクター用のアクション基底
    /// </summary>
    [Serializable]
    public abstract class ActorAction<TActionClip> : IActorAction
        where TActionClip : IActorActionClip {
        /// <summary>
        /// アクションClipに関する情報
        /// </summary>
        [Serializable]
        public class ClipInfo : IActorAction.IClipInfo {
            [Tooltip("モーション制御用クリップ")]
            public TActionClip actionClip;
            [Tooltip("イベント指定用クリップ")]
            public SequenceClip[] sequenceClips;
            [Tooltip("ループ再生か")]
            public bool loop;

            IActorActionClip IActorAction.IClipInfo.ActionClip => actionClip;
            SequenceClip[] IActorAction.IClipInfo.SequenceClips => sequenceClips;
            bool IActorAction.IClipInfo.Loop => loop;
        }

        [Tooltip("クリップ情報")]
        public ClipInfo[] clipInfos;

        IActorAction.IClipInfo[] IActorAction.ClipInfos => clipInfos.Cast<IActorAction.IClipInfo>().ToArray();
    }
}