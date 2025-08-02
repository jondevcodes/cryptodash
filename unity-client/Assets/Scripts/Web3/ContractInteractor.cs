using Nethereum.Contracts;
using Nethereum.ABI.FunctionEncoding.Attributes;

public class ContractInteractor : MonoBehaviour
{
    [Function("joinGame")]
    public class JoinGameFunction : FunctionMessage
    {
        [Parameter("bytes32", "gameId", 1)]
        public byte[] GameId;
    }

    public static JoinGameFunction CreateJoinGameTx(string gameId) {
        return new JoinGameFunction {
            GameId = System.Text.Encoding.UTF8.GetBytes(gameId)
        };
    }
}