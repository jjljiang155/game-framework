using UnityEngine;

namespace GameFramework.CameraSystems {
    /// <summary>
    /// 仮想カメラ登録用のグループ
    /// </summary>
    public class CameraGroup : MonoBehaviour {
        [SerializeField, Tooltip("登録キー")]
        private string _key = "";
        [SerializeField, Tooltip("仮想カメラが登録されているRootTObject")]
        private GameObject _virtualCameraRoot;

        /// <summary>登録キー</summary>
        public string Key => string.IsNullOrWhiteSpace(_key) ? "Unknown" : _key;
        /// <summary>仮想カメラが登録されているRootObject</summary>
        public GameObject CameraRoot => _virtualCameraRoot;
    }
}