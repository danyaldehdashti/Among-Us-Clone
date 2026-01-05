using System;
using System.Collections;
using UnityEngine;

namespace The_Clue.Networking
{
    public class ConnectionStatusDTO
    {
        public bool IsTempDisconnected { get; set; }
        public bool IsConnected { get; set; }
        public bool IsFailed { get; set; }

    }
    public class ClientConnectionManager : ClientBehaviour
    {
        enum ConnectionStatus
        {
            Initial,
            Connected,
            Disconnected,
            TryingToConnect
        }
        public static ClientConnectionManager Instance { get; private set; }



        private ConnectionStatus _connectionStatus;

        private Coroutine _retryCoroutine = null;
        private int _retryCount = 0;



        private int _checkForConnectionCount = 0;
        private bool _isCheckingForClientConnection = false;
        private int _keepAliveConnectionInterval = 60;
        private const float _checkForConnectionInterval = 1f;

        public event Action<ConnectionStatusDTO> OnConnectionStatusChange;
        public override void Awake()
        {
            base.Awake();
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this);
            }
            else if (Instance != this)
            {
                Debug.Log($"Instance already exists, destroying object!");
                Destroy(this);
            }

        }
        private void Start()
        {
            _connectionStatus = ConnectionStatus.Initial;
            Client.Instance.OnConnectionStatus += OnConnectionState;
            StartCoroutine(CheckForConnection_Coroutine());

        }
        IEnumerator CheckForConnection_Coroutine()
        {
            while (true)
            {
                switch (_connectionStatus)
                {
                    case ConnectionStatus.TryingToConnect:
                        var connectionStatusDTO = new ConnectionStatusDTO()
                        {
                            IsTempDisconnected = true,
                            IsConnected = false,
                            IsFailed = false,
                        };
                        OnConnectionStatusChange?.Invoke(connectionStatusDTO);
                        break;
                }
                CheckingForConnectionCall();
                yield return new WaitForSeconds(_checkForConnectionInterval);
            }
        }
        private void CheckingForConnectionCall()
        {
            _checkForConnectionCount++;
            if (_checkForConnectionCount != _keepAliveConnectionInterval)
            {
                return;
            }
            if (_isCheckingForClientConnection == true)
            {
                if (_connectionStatus == ConnectionStatus.Connected)
                {
                    _connectionStatus = ConnectionStatus.Disconnected;
                    return;
                }
            }
            _isCheckingForClientConnection = true;

            _checkForConnectionCount = 0;
            ClientSend.PerformConnectionCheck();
        }
        private void OnDestroy()
        {
            Client.Instance.OnConnectionStatus -= OnConnectionState;
        }
        private void OnConnectionState(bool isConnected)
        {
            _connectionStatus = isConnected ? ConnectionStatus.Connected : ConnectionStatus.Disconnected;

            HandleNewState();
        }
        private void HandleNewState()
        {

            if (_connectionStatus == ConnectionStatus.Connected)
            {
                if (_retryCoroutine != null)
                {
                    StopCoroutine(_retryCoroutine);
                }
                var connectionStatusDTO2 = new ConnectionStatusDTO()
                {
                    IsTempDisconnected = false,
                    IsConnected = true,
                    IsFailed = false,
                };
                OnConnectionStatusChange?.Invoke(connectionStatusDTO2);
                _retryCoroutine = null;
                _retryCount = 0;
                return;
            }
            var connectionStatusDTO = new ConnectionStatusDTO()
            {
                IsTempDisconnected = true,
                IsConnected = false,
                IsFailed = false,
            };
            OnConnectionStatusChange?.Invoke(connectionStatusDTO);
            if (_retryCoroutine != null)
            {

                return;
            }
            _retryCoroutine = StartCoroutine(RetryConnecting_CoRoutine());
        }
        /// <summary>
        /// This Is Starting The Connection Chain, Mainly Will be Called From UserConsent since it's the starter of the app from the first time
        /// </summary>
        public void TryToConnectToServer()
        {
            if (!Client.Instance.GetConnected())
            {
                Client.Instance.ConnectToServer();
                _retryCoroutine = null;
                _retryCount = 0;
                _retryCoroutine = StartCoroutine(RetryConnecting_CoRoutine());
                return;
            }

            if (PlayerPrefs.GetString(Constants.AUTHENTICAION_TOKEN, string.Empty) == string.Empty)
            {
                var connectionStatusDTO2 = new ConnectionStatusDTO()
                {
                    IsTempDisconnected = false,
                    IsConnected = true,
                    IsFailed = false,
                };
                OnConnectionStatusChange?.Invoke(connectionStatusDTO2);
                return;

            }
            var connectionStatusDTO = new ConnectionStatusDTO()
            {
                IsTempDisconnected = false,
                IsConnected = true,
                IsFailed = false,
            };
            OnConnectionStatusChange?.Invoke(connectionStatusDTO);
            return;


        }
        private IEnumerator RetryConnecting_CoRoutine()
        {

            while (true)
            {
                if (_connectionStatus == ConnectionStatus.Connected)
                {
                    break;
                }
                if (_connectionStatus == ConnectionStatus.Disconnected)
                {
                    yield return new WaitForSeconds(1f);
                    _connectionStatus = ConnectionStatus.TryingToConnect;
                }
                if (_connectionStatus == ConnectionStatus.Initial)
                {
                    yield return new WaitForSeconds(10f);
                    _connectionStatus = ConnectionStatus.TryingToConnect;
                }
                Client.Instance.ConnectToServer();
                _retryCount++;
                yield return new WaitForSeconds(10f);
                if (_retryCount == 3)
                {
                    var connectionStatusDTO = new ConnectionStatusDTO()
                    {
                        IsTempDisconnected = false,
                        IsConnected = false,
                        IsFailed = true,
                    };
                    OnConnectionStatusChange?.Invoke(connectionStatusDTO);
                    break;
                }
            }
        }

        public void ClientConnectionSuccess()
        {
            _isCheckingForClientConnection = false;
            _checkForConnectionCount = 0;
            return;
        }
    }
}