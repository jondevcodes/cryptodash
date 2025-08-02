using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Web3/Chain Settings")]
public class ChainSettings : ScriptableObject
{
    [Serializable]
    public struct Network
    {
        public string name;
        public string chainId;
        public string rpcUrl;
    }

    public Network[] supportedNetworks = {
        new Network {
            name = "Polygon Mainnet",
            chainId = "137",
            rpcUrl = "https://polygon-rpc.com"
        },
        new Network {
            name = "Mumbai Testnet",
            chainId = "80001",
            rpcUrl = "https://rpc-mumbai.maticvigil.com"
        }
    };
}