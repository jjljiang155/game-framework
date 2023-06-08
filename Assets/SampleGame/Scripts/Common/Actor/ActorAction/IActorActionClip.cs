using ActionSequencer;

namespace SampleGame {
    /// <summary>
    /// アクター用のアクションインターフェース
    /// </summary>
    public interface IActorActionClip {
        // 再生するSequenceCLipリスト
        SequenceClip[] SequenceClips { get; }
    }
}