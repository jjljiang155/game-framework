using System;
using System.Collections;
using System.Collections.Generic;
using ActionSequencer;
using GameFramework.Core;
using UnityEngine;

namespace SampleGame {
    /// <summary>
    /// ActorActionの再生用クラス
    /// </summary>
    public class ActorActionPlayer {
        private SequenceController _sequenceController;
        private LayeredTime _layeredTime;
        private List<IActorActionResolver> _resolvers = new();

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ActorActionPlayer(SequenceController sequenceController, LayeredTime layeredTime) {
            _sequenceController = sequenceController;
            _layeredTime = layeredTime;
        }
        
        /// <summary>
        /// Action再生用のResolverの設定
        /// </summary>
        public void AddResolver(IActorActionResolver resolver) {
            _resolvers.Add(resolver);
        }

        /// <summary>
        /// Action再生用のResolverを削除
        /// </summary>
        public void RemoveResolver(IActorActionResolver resolver) {
            _resolvers.Remove(resolver);
        }

        /// <summary>
        /// Action再生用のResolverを全削除
        /// </summary>
        public void RemoveResolvers() {
            _resolvers.Clear();
        }

        /// <summary>
        /// Actionの再生ルーチン
        /// ※UpdateタイミングをActorの更新に揃えてもらうため、IEnumeratorによる公開をしています
        /// </summary>
        public IEnumerator PlayActionRoutine(IActorAction action, IScope scope, Action onFinishedAction = null, params object[] args) {
            // Resolverを探す
            var foundResolver = FindResolver(action);
            if (foundResolver == null) {
                Debug.LogWarning("Not found resolver.");
                yield break;
            }

            // Actionの再生
            yield return foundResolver.PlayActionRoutine(action, args, scope, _sequenceController, _layeredTime, onFinishedAction);
        }

        /// <summary>
        /// Resolverを探す
        /// </summary>
        private IActorActionResolver FindResolver(IActorAction action) {
            return _resolvers.Find(x => x.CheckActionable(action));
        }
    }
}