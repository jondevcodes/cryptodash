using UnityEngine;
using System;
using Nethereum.Unity.Rpc;

public class Web3Manager : MonoBehaviour
{
    public static Web3Manager Instance { get; private set; }
    
    [SerializeField] private string contractAddress;
    [SerializeField] private string chainId = "137"; // Polygon Mainnet
    
    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }
    
    public void Initialize(Action<bool> callback) {
        // Check if Web3 wallet is available
        #if UNITY_WEBGL
        if (!Web3GL.IsConnected()) {
            callback?.Invoke(false);
            return;
        }
        #endif
        callback?.Invoke(true);
    }
}