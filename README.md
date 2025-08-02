# CryptoDash: Web3 Battle Royale Obstacle Course

![CryptoDash Banner](https://via.placeholder.com/1200x400?text=CryptoDash+Web3+Battle+Royale)

**CryptoDash** is a blockchain-powered multiplayer battle royale game where players compete in real-time obstacle courses, paying entry fees in MATIC cryptocurrency with the last player standing winning the pooled prize.

## 🎮 Key Features

- 💰 **Winner-Takes-All Crypto Prizes**: Compete for MATIC rewards
- 🔐 **Secure Web3 Integration**: MetaMask wallet authentication
- ⚡ **Real-Time Multiplayer**: Fast-paced obstacle course battles
- 🌐 **Cross-Platform Play**: Unity WebGL client + React lobby
- 🛡️ **Provably Fair**: On-chain payouts with anti-cheat measures

## 🚀 Tech Stack

| Component            | Technology                          |
|----------------------|-------------------------------------|
| **Blockchain**       | Polygon (Mumbai Testnet/Mainnet)    |
| **Smart Contracts**  | Solidity + Hardhat                  |
| **Game Client**      | Unity (WebGL Export)                |
| **Game Server**      | Node.js + Colyseus                  |
| **Frontend**         | React.js + Next.js                  |
| **Wallet Integration**| ethers.js + Web3GL                  |
| **Infrastructure**   | Vercel (Frontend) + Fly.io (Backend)|

## 📂 Project Structure

```bash
cryptodash/
├── contracts/          # Smart contracts
├── server/             # Game server (Node.js + Colyseus)
├── unity-client/       # Unity game source
├── web/                # React frontend lobby
└── docs/               # Project documentation
```

## ⚙️ System Architecture

```mermaid
graph LR
    A[Player] -->|MetaMask| B[React Lobby]
    B -->|WebSockets| C[Colyseus Server]
    B -->|WebGL| D[Unity Client]
    C -->|Ethers.js| E[Polygon Contract]
    D -->|Web3GL| E
    E -->|MATIC| F[Winner Wallet]
```

## 🛠️ Installation & Setup

### Prerequisites
- Node.js v18+
- Unity 2022.3+
- MetaMask wallet
- MATIC tokens (Testnet for development)

### Quick Start
```bash
# 1. Clone repository
git clone https://github.com/your-username/cryptodash.git
cd cryptodash

# 2. Install dependencies
cd contracts && npm install
cd ../server && npm install
cd ../web && npm install

# 3. Set environment variables
cp .env.example .env
# Edit with your keys and addresses

# 4. Deploy contract to Mumbai
cd ../contracts
npx hardhat run scripts/deploy.js --network mumbai

# 5. Start game server
cd ../server
npm run dev

# 6. Start frontend
cd ../web
npm run dev
```

## 🎮 Playing CryptoDash

1. **Connect Wallet**  
   Log in with MetaMask to enter the lobby
   
2. **Pay Entry Fee**  
   Deposit 0.05 MATIC to join a game

3. **Race to Survive**  
   Navigate the obstacle course while others get eliminated

4. **Claim Your Prize**  
   Last player standing automatically receives the pooled MATIC

## 🔒 Security Features

- **Smart Contract Whitelisting**: Only authorized servers can trigger payouts
- **Signed Winner Claims**: Cryptographic verification of game results
- **Anti-Cheat Systems**: Server-side movement validation
- **Gas Optimization**: Minimal on-chain operations
- **Replay Protection**: Timestamped blockchain transactions

## 🌐 Deployment

### Smart Contracts
```bash
npx hardhat run scripts/deploy.js --network polygon
```

### Game Server
```bash
flyctl launch --name cryptodash-server
```

### Frontend
```bash
vercel deploy --prod
```

## 📜 Documentation

- [ARCHITECTURE.md](docs/ARCHITECTURE.md) - System design overview
- [DEPLOYMENT.md](docs/DEPLOYMENT.md) - Setup and deployment guide
- [SECURITY.md](docs/SECURITY.md) - Security protocols and practices
- [SMART_CONTRACTS.md](docs/SMART_CONTRACTS.md) - Contract specifications

## 🤝 Contributing

We welcome contributions! Please follow these steps:

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a pull request

## 📄 License

CryptoDash is released under the [MIT License](LICENSE).

---

**Ready to battle?** Connect your wallet at  and start dashing for crypto!

> **Disclaimer**: CryptoDash involves real cryptocurrency transactions. Play responsibly.