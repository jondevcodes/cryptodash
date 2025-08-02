using Nethereum.Unity.Metamask;
using UnityEngine;

public class TransactionHandler : MonoBehaviour
{
    public void SendTransaction(string contractABI, string functionName, params object[] parameters) {
        #if UNITY_WEBGL
        StartCoroutine(Web3GL.SendContract(
            functionName,
            contractABI,
            ContractManager.Instance.ContractAddress,
            parameters,
            "0.05", // MATIC value
            gasLimit: 500000,
            onSuccess: (txHash) => Debug.Log($"TX Hash: {txHash}"),
            onError: (error) => Debug.LogError(error)
        ));
        #endif
    }
}