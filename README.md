# NeuralSnake

## About the Project

NeuralSnake is a reinforcement learning implementation of the classic Snake game in Unity. The project trains an AI agent to play Snake using Q-Learning, demonstrating neural network-based decision making in a grid-based environment.

## Key Features

- Q-Learning agent for autonomous snake control
- Grid-based environment with configurable size and wrapping
- Reward system based on food consumption and movement efficiency
- Real-time training feedback with episode tracking
- Support for both agent-controlled and player-controlled snakes

## NNW Package

This project uses the **NNW** (Neural Network Wrapper) package for reinforcement learning functionality. NNW provides:

- `QLearningAgent`: Q-Learning implementation with epsilon-greedy policy
- `IEnvironment`: Standard RL environment interface
- Policy management (Epsilon-Greedy with exponential decay)
- State and action handling for discrete environments

**Repository:** https://github.com/SoraAsc/NNW

## Future Enhancements

- Multi-agent training scenarios
- Visualization tools for training progress and manipulation
- Difficulty scaling and maybe game variations
