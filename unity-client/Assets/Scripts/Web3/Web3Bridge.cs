// Assets/Scripts/Web3/Web3Bridge.cs
using UnityEngine;
using System.Runtime.InteropServices;

public class Web3Bridge : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern int Web3_Init();
    
    [DllImport("__Internal")]
    private static extern void Web3_Connect(
        string callbackObj, 
        string callbackFunc
    );

    public bool IsWeb3Available()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        return Web3_Init() == 1;
        #else
        return false; // Mock in editor
        #endif
    }

    public void ConnectWallet(
        MonoBehaviour callbackHandler, 
        string callbackMethod
    ) {
        #if UNITY_WEBGL && !UNITY_EDITOR
        Web3_Connect(
            callbackHandler.name, 
            callbackMethod
        );
        #endif
    }
}