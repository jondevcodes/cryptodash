// Updated contract name and events
contract CryptoDash {
    event GameCreated(bytes32 gameId);
    event DashWinner(bytes32 gameId, address winner, uint256 amount);
    
    constructor(uint256 _entryFee, address _server) {
        // ... (keep logic, change event emissions)
    }
}