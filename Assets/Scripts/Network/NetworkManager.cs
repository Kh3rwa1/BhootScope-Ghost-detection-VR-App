using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using BhootScope.Utils;
using BhootScope.Game;

namespace BhootScope.Network
{
    /// <summary>
    /// Network session state.
    /// </summary>
    public enum NetworkSessionState
    {
        Disconnected,
        Connecting,
        Connected,
        Hosting,
        InLobby,
        InGame
    }

    /// <summary>
    /// Player network data.
    /// </summary>
    [Serializable]
    public struct PlayerNetworkData : INetworkSerializable, IEquatable<PlayerNetworkData>
    {
        public ulong ClientId;
        public FixedString64Bytes PlayerName;
        public bool IsReady;
        public float Sanity;
        public Vector3 Position;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref PlayerName);
            serializer.SerializeValue(ref IsReady);
            serializer.SerializeValue(ref Sanity);
            serializer.SerializeValue(ref Position);
        }

        public bool Equals(PlayerNetworkData other)
        {
            return ClientId == other.ClientId;
        }

        public override int GetHashCode()
        {
            return ClientId.GetHashCode();
        }
    }

    /// <summary>
    /// Main network manager for multiplayer functionality using Unity Netcode.
    /// Handles session management, player synchronization, and game state replication.
    /// </summary>
    public class BhootScopeNetworkManager : Singleton<BhootScopeNetworkManager>
    {
        [Header("Network Configuration")]
        [SerializeField] private int _maxPlayers = 4;
        [SerializeField] private int _tickRate = 60;
        [SerializeField] private float _connectionTimeout = 30f;
        [SerializeField] private int _reconnectionAttempts = 3;

        [Header("Prefabs")]
        [SerializeField] private GameObject _playerPrefab;
        [SerializeField] private GameObject _ghostPrefab;

        private NetworkSessionState _sessionState = NetworkSessionState.Disconnected;
        private Dictionary<ulong, PlayerNetworkData> _connectedPlayers = new Dictionary<ulong, PlayerNetworkData>();
        private int _currentReconnectionAttempt;
        private float _connectionTimer;

        // Events
        public event Action<NetworkSessionState> OnSessionStateChanged;
        public event Action<ulong, PlayerNetworkData> OnPlayerConnected;
        public event Action<ulong> OnPlayerDisconnected;
        public event Action<string> OnConnectionError;
        public event Action OnGameStarted;

        /// <summary>
        /// Gets the current session state.
        /// </summary>
        public NetworkSessionState SessionState => _sessionState;

        /// <summary>
        /// Gets whether we are the host.
        /// </summary>
        public bool IsHost => NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost;

        /// <summary>
        /// Gets whether we are connected.
        /// </summary>
        public bool IsConnected => NetworkManager.Singleton != null && NetworkManager.Singleton.IsConnectedClient;

        /// <summary>
        /// Gets the local client ID.
        /// </summary>
        public ulong LocalClientId => NetworkManager.Singleton?.LocalClientId ?? 0;

        /// <summary>
        /// Gets all connected players.
        /// </summary>
        public IReadOnlyDictionary<ulong, PlayerNetworkData> ConnectedPlayers => _connectedPlayers;

        protected override void Awake()
        {
            base.Awake();
            InitializeNetworkManager();
        }

        /// <summary>
        /// Initializes the network manager.
        /// </summary>
        private void InitializeNetworkManager()
        {
            // Load config values
            if (GameConfig.Instance != null)
            {
                _maxPlayers = GameConfig.Instance.MaxPlayersPerSession;
                _tickRate = GameConfig.Instance.NetworkTickRate;
                _connectionTimeout = GameConfig.Instance.ConnectionTimeout;
                _reconnectionAttempts = GameConfig.Instance.ReconnectionAttempts;
            }

            Logger.LogInfo("BhootScope Network Manager initialized");
        }

        private void Start()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnect;
                NetworkManager.Singleton.OnServerStarted += OnServerStarted;
                NetworkManager.Singleton.OnTransportFailure += OnTransportFailure;
            }
        }

        private void OnDestroy()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnect;
                NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
                NetworkManager.Singleton.OnTransportFailure -= OnTransportFailure;
            }
        }

        /// <summary>
        /// Starts hosting a new game session.
        /// </summary>
        /// <param name="playerName">The host player's name</param>
        /// <returns>True if hosting started successfully</returns>
        public bool StartHost(string playerName)
        {
            if (NetworkManager.Singleton == null)
            {
                Logger.LogError("NetworkManager.Singleton is null. Cannot start host.");
                OnConnectionError?.Invoke("Network system not initialized");
                return false;
            }

            try
            {
                SetSessionState(NetworkSessionState.Hosting);

                // Configure network settings
                NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
                NetworkManager.Singleton.ConnectionApprovalCallback = ApproveConnection;

                bool result = NetworkManager.Singleton.StartHost();

                if (result)
                {
                    Logger.LogInfo($"Started hosting as {playerName}");
                    RegisterLocalPlayer(playerName);
                }
                else
                {
                    SetSessionState(NetworkSessionState.Disconnected);
                    OnConnectionError?.Invoke("Failed to start host");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to start host: {ex.Message}");
                SetSessionState(NetworkSessionState.Disconnected);
                OnConnectionError?.Invoke(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Joins an existing game session.
        /// </summary>
        /// <param name="address">Server address</param>
        /// <param name="port">Server port</param>
        /// <param name="playerName">The joining player's name</param>
        /// <returns>True if connection attempt started</returns>
        public bool JoinGame(string address, ushort port, string playerName)
        {
            if (NetworkManager.Singleton == null)
            {
                Logger.LogError("NetworkManager.Singleton is null. Cannot join game.");
                OnConnectionError?.Invoke("Network system not initialized");
                return false;
            }

            try
            {
                SetSessionState(NetworkSessionState.Connecting);
                _currentReconnectionAttempt = 0;
                _connectionTimer = 0f;

                // Configure transport
                var transport = NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
                if (transport != null)
                {
                    transport.SetConnectionData(address, port);
                }

                bool result = NetworkManager.Singleton.StartClient();

                if (result)
                {
                    Logger.LogInfo($"Connecting to {address}:{port} as {playerName}");
                }
                else
                {
                    SetSessionState(NetworkSessionState.Disconnected);
                    OnConnectionError?.Invoke("Failed to start client");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to join game: {ex.Message}");
                SetSessionState(NetworkSessionState.Disconnected);
                OnConnectionError?.Invoke(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Disconnects from the current session.
        /// </summary>
        public void Disconnect()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.Shutdown();
            }

            _connectedPlayers.Clear();
            SetSessionState(NetworkSessionState.Disconnected);
            Logger.LogInfo("Disconnected from session");
        }

        /// <summary>
        /// Starts the game (host only).
        /// </summary>
        public void StartGame()
        {
            if (!IsHost)
            {
                Logger.LogWarning("Only the host can start the game");
                return;
            }

            SetSessionState(NetworkSessionState.InGame);
            OnGameStarted?.Invoke();

            // Notify all clients
            StartGameClientRpc();
            Logger.LogInfo("Game started");
        }

        [ClientRpc]
        private void StartGameClientRpc()
        {
            if (!IsHost)
            {
                SetSessionState(NetworkSessionState.InGame);
                OnGameStarted?.Invoke();
            }
        }

        /// <summary>
        /// Connection approval callback for the host.
        /// </summary>
        private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            // Check if we've reached max players
            if (_connectedPlayers.Count >= _maxPlayers)
            {
                response.Approved = false;
                response.Reason = "Server is full";
                Logger.LogWarning($"Connection rejected: Server full ({_connectedPlayers.Count}/{_maxPlayers})");
                return;
            }

            // Check game state
            if (_sessionState == NetworkSessionState.InGame)
            {
                response.Approved = false;
                response.Reason = "Game already in progress";
                Logger.LogWarning("Connection rejected: Game in progress");
                return;
            }

            response.Approved = true;
            response.CreatePlayerObject = true;
            response.PlayerPrefabHash = null; // Use default player prefab

            Logger.LogInfo($"Connection approved for client {request.ClientNetworkId}");
        }

        /// <summary>
        /// Called when a client connects.
        /// </summary>
        private void OnClientConnected(ulong clientId)
        {
            Logger.LogInfo($"Client connected: {clientId}");

            if (IsHost)
            {
                // Add player data
                var playerData = new PlayerNetworkData
                {
                    ClientId = clientId,
                    PlayerName = $"Player_{clientId}",
                    IsReady = false,
                    Sanity = 100f,
                    Position = Vector3.zero
                };

                _connectedPlayers[clientId] = playerData;
                OnPlayerConnected?.Invoke(clientId, playerData);

                // Sync player list to all clients
                SyncPlayerListClientRpc();
            }
            else if (clientId == LocalClientId)
            {
                SetSessionState(NetworkSessionState.InLobby);
            }
        }

        /// <summary>
        /// Called when a client disconnects.
        /// </summary>
        private void OnClientDisconnect(ulong clientId)
        {
            Logger.LogInfo($"Client disconnected: {clientId}");

            if (_connectedPlayers.ContainsKey(clientId))
            {
                _connectedPlayers.Remove(clientId);
                OnPlayerDisconnected?.Invoke(clientId);
            }

            if (clientId == LocalClientId && _sessionState != NetworkSessionState.Disconnected)
            {
                HandleDisconnection();
            }
        }

        /// <summary>
        /// Called when the server starts.
        /// </summary>
        private void OnServerStarted()
        {
            SetSessionState(NetworkSessionState.InLobby);
            Logger.LogInfo("Server started successfully");
        }

        /// <summary>
        /// Called when transport fails.
        /// </summary>
        private void OnTransportFailure()
        {
            Logger.LogError("Transport failure occurred");
            HandleDisconnection();
        }

        /// <summary>
        /// Handles disconnection and reconnection attempts.
        /// </summary>
        private void HandleDisconnection()
        {
            if (_currentReconnectionAttempt < _reconnectionAttempts && _sessionState == NetworkSessionState.InGame)
            {
                _currentReconnectionAttempt++;
                Logger.LogWarning($"Attempting reconnection ({_currentReconnectionAttempt}/{_reconnectionAttempts})");
                // Implement reconnection logic here
            }
            else
            {
                SetSessionState(NetworkSessionState.Disconnected);
                OnConnectionError?.Invoke("Connection lost");
            }
        }

        /// <summary>
        /// Registers the local player.
        /// </summary>
        private void RegisterLocalPlayer(string playerName)
        {
            var playerData = new PlayerNetworkData
            {
                ClientId = LocalClientId,
                PlayerName = playerName,
                IsReady = false,
                Sanity = 100f,
                Position = Vector3.zero
            };

            _connectedPlayers[LocalClientId] = playerData;
        }

        /// <summary>
        /// Sets the player ready state.
        /// </summary>
        public void SetPlayerReady(bool isReady)
        {
            if (_connectedPlayers.TryGetValue(LocalClientId, out var data))
            {
                data.IsReady = isReady;
                _connectedPlayers[LocalClientId] = data;

                if (IsHost)
                {
                    SyncPlayerListClientRpc();
                }
                else
                {
                    SetPlayerReadyServerRpc(isReady);
                }
            }
        }

        [ServerRpc(RequireOwnership = false)]
        private void SetPlayerReadyServerRpc(bool isReady, ServerRpcParams rpcParams = default)
        {
            ulong clientId = rpcParams.Receive.SenderClientId;
            if (_connectedPlayers.TryGetValue(clientId, out var data))
            {
                data.IsReady = isReady;
                _connectedPlayers[clientId] = data;
                SyncPlayerListClientRpc();
            }
        }

        [ClientRpc]
        private void SyncPlayerListClientRpc()
        {
            // Sync player data to all clients
            Logger.LogDebug($"Syncing player list: {_connectedPlayers.Count} players");
        }

        /// <summary>
        /// Updates the player position for network synchronization.
        /// </summary>
        public void UpdatePlayerPosition(Vector3 position)
        {
            if (_connectedPlayers.TryGetValue(LocalClientId, out var data))
            {
                data.Position = position;
                _connectedPlayers[LocalClientId] = data;
            }
        }

        /// <summary>
        /// Updates the player sanity for network synchronization.
        /// </summary>
        public void UpdatePlayerSanity(float sanity)
        {
            if (_connectedPlayers.TryGetValue(LocalClientId, out var data))
            {
                data.Sanity = sanity;
                _connectedPlayers[LocalClientId] = data;
            }
        }

        /// <summary>
        /// Sets the session state and fires the event.
        /// </summary>
        private void SetSessionState(NetworkSessionState newState)
        {
            if (_sessionState != newState)
            {
                _sessionState = newState;
                OnSessionStateChanged?.Invoke(newState);
                Logger.LogDebug($"Session state changed to: {newState}");
            }
        }

        /// <summary>
        /// Checks if all players are ready.
        /// </summary>
        public bool AreAllPlayersReady()
        {
            if (_connectedPlayers.Count == 0)
                return false;

            foreach (var player in _connectedPlayers.Values)
            {
                if (!player.IsReady)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Gets the player count.
        /// </summary>
        public int PlayerCount => _connectedPlayers.Count;
    }
}
