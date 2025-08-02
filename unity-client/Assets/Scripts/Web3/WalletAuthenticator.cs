using UnityEngine;
using System.Runtime.InteropServices;

public class WalletAuthenticator : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void ConnectWallet();
    
    [DllImport("__Internal")]
    private static extern string GetWalletAddress();
    
    public void Connect(Action<string> onConnected) {
        #if UNITY_WEBGL && !UNITY_EDITOR
        ConnectWallet();
        StartCoroutine(WaitForAddress(onConnected));
        #else
        Debug.Log("Mock connection in editor");
        onConnected?.Invoke("0xMockAddress");
        #endif
    }
    
    private IEnumerator WaitForAddress(Action<string> callback) {
        string address = "";
        while(string.IsNullOrEmpty(address)) {
            address = GetWalletAddress();
            yield return new WaitForSeconds(0.5f);
        }
        callback?.Invoke(address);
    }
}