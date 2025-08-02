// Assets/Plugins/WebGL/Web3GL.jslib
mergeInto(LibraryManager.library, {
  Web3_Init: function() {
    if (typeof window.ethereum !== 'undefined') {
      console.log("MetaMask detected");
      return 1;
    }
    return 0;
  },

  Web3_Connect: function(callbackObj, callbackFunc) {
    window.ethereum.request({ method: 'eth_requestAccounts' })
      .then(accounts => {
        const addr = accounts[0];
        UnityInstance.SendMessage(
          callbackObj, 
          callbackFunc, 
          addr
        );
      });
  },

  Web3_SendContract: function(
    contractAddress, 
    abi, 
    method, 
    parameters, 
    value, 
    callbackObj, 
    callbackFunc
  ) {
    const params = {
      to: contractAddress,
      data: web3.eth.abi.encodeFunctionCall(
        JSON.parse(abi), 
        JSON.parse(parameters)
      ),
      value: value
    };

    window.ethereum.request({
      method: 'eth_sendTransaction',
      params: [params]
    }).then(txHash => {
      UnityInstance.SendMessage(
        callbackObj, 
        callbackFunc, 
        txHash
      );
    });
  }
});