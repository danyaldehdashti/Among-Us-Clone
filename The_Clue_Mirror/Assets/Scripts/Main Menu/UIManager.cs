using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Mirror;
using TMPro;
using System;
using System.Text.RegularExpressions;
using The_Clue.Networking;
using The_Clue.Utils;

namespace The_Clue
{
    public partial class UIManager : ClientBehaviour
    {
        public static UIManager Instance { get; private set; }

        private bool canPassAd = false;

        [Header("SignUp Fields")]
        public InputField usernameFieldSignUp;
        public TMP_InputField passwordSignUp;
        public TMP_InputField confirmPasswordSignUp;
        public InputField emailSignUp;
        public Toggle rememberMeToggleSignUp;

        [Header("SignIn Fields")]
        public InputField usernameFieldSignIn;
        public TMP_InputField passwordSignIn;
        public Toggle rememberMeToggleSignIn;

        [Header("Password Recovery Request")]
        public InputField emailRecovery;

        [Header("Password Recovery Final")]
        public InputField recoveryCode;
        public TMP_InputField passwordRecovery;
        public TMP_InputField confirmPasswordRecovery;

        [Header("Account Deletion Password")]
        public TMP_InputField passwordDeletionConfirm;

        [Header("Password Recovery Windows")]
        public GameObject passwordRecoveryWindow;
        public GameObject passwordRecoveryFinalWindow;

        [Header("Create And Join Menus")]
        public GameObject privateGameMenu;
        public GameObject publicGameMenu;
        [Header("Other Menus")]
        
        public GameObject waitingMenu;
        public GameObject mainMenu;
        public GameObject connectingToServer;
        public GameObject shopError = null;

        [Header("All menus For reconnection")]
        public List<GameObject> allMenus;

        public TMP_InputField matchIDInputField;

        public string privacyUrl;
        [Header("AuthenticationMenus")]
        public GameObject authenticationMenu;
        public GameObject loginMenu;
        public GameObject signUpMenu;
        public GameObject searchingMenu;

        public GameObject creatingRoomMenu;

        public GameObject messageBox;
        public Text messageBoxText;

        [Header("Connection Stuff")]
        public GameObject ConnectionFailedWindow;
        public GameObject ReconnectingAnimation;

        public override void Awake()
        {
            base.Awake();

            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Debug.Log("Instance already exists, destroying object!");
                Destroy(this);
            }
        }
        private void Start()
        {
            if (((MyNetworkManager)NetworkManager.singleton).testScene)
                return;
            SetupEventsCallbacks();
            ClientConnectionManager.Instance.TryToConnectToServer();

        }
        private void OnDestroy() => RelinquishEvents();


        public void GotoMainMenu()
        {
            authenticationMenu.SetActive(false);
            loginMenu.SetActive(false);
            signUpMenu.SetActive(false);
            mainMenu.SetActive(true);
            AdMobManager.Instance.RequestBannerAd();
            AdMobManager.Instance.CheckForInterstitial();
        }


        #region Password Recovery

        public void OnButtonPasswordRecovery()
        {
            string _email = emailRecovery.text;
            ClientSend.ResetPassword(_email);
        }
        public void EnablePasswordChoosing()
        {
            passwordRecoveryWindow.SetActive(false);
            passwordRecoveryFinalWindow.SetActive(true);
        }
        public void OnButtonPasswordFinalRecovery()
        {
            string _recoveryCode = recoveryCode.text;
            string _password = passwordRecovery.text;
            string _confirmPassword = confirmPasswordRecovery.text;

            if (_confirmPassword != _password)
            {
                ShowMessage("Password confirmation failed, Make sure you're typing them correctly");
                return;
            }
            ClientSend.ResetPasswordFinalization(_password, _recoveryCode);
        }
        #endregion
        public void OnButtonSignIn()
        {
            string _username = usernameFieldSignIn.text;
            string _password = passwordSignIn.text;

            PlayerPrefs.SetString(Constants.USERNAME, usernameFieldSignIn.text);
            if (_username == string.Empty || _password == string.Empty)
            {
                ShowMessage("Username and Password fields cannot be empty.");
                MessageReceivedUnfreeze?.Invoke();
                return;
            }
            bool _isRememberedOnThisDecvice = rememberMeToggleSignIn.isOn;

            ClientSend.SignIn(_username, _password, _isRememberedOnThisDecvice);
        }

        public void OnButtonSignUp()
        {
            string _username = usernameFieldSignUp.text;
            string _password = passwordSignUp.text;
            string _confirmPassword = confirmPasswordSignUp.text;
            string _email = emailSignUp.text;
            PlayerPrefs.SetString(Constants.USERNAME, _username);


            if (_confirmPassword != _password)
            {
                ShowMessage("Password confirmation failed, Make sure you're typing them correctly");
                MessageReceivedUnfreeze?.Invoke();
                return;
            }
            if (_username == string.Empty || _password == string.Empty || _email == string.Empty || _confirmPassword == string.Empty)
            {
                ShowMessage("None of the fields can be empty.");
                MessageReceivedUnfreeze?.Invoke();
                return;
            }

            string _regExPattern = @"^[A-Z|a-z][A-Za-z|0-9|_]{2,19}$";
            try
            {
                if (!Regex.IsMatch(_username, _regExPattern))
                {
                    ShowMessage("Username can only contain alphanumeric characters.");
                    MessageReceivedUnfreeze?.Invoke();
                    return;
                }



            }
            catch (RegexMatchTimeoutException)
            {
                ShowMessage("Username can only contain alphanumeric characters.");
                MessageReceivedUnfreeze?.Invoke();
                return;
            }
            if (_username.Length < 3 && _username.Length > 20)
            {
                ShowMessage("Username length should be at least 3 and at most 20 characters.");
                MessageReceivedUnfreeze?.Invoke();
                return;
            }
            bool _isRememberedOnThisDevice = rememberMeToggleSignUp.isOn;
            PlayerPrefs.SetString(Constants.USERNAME, usernameFieldSignUp.text);

            ClientSend.SignUp(_username, _password, _email, _isRememberedOnThisDevice);
        }


        public void OnButtonHostRequestPrivate()
        {
            creatingRoomMenu.SetActive(true);
            Client.Instance.hostRequester = true;
            Analytics.Instance.HostPrivateEvent();
            ClientSend.HostRequest(true);
        }
        public void OnButtonHostRequestPublic()
        {
            creatingRoomMenu.SetActive(true);

            Client.Instance.hostRequester = true;
            Analytics.Instance.HostPublicEvent();
            ClientSend.HostRequest(false);
        }
        /// <summary>
        /// Adivery Replacement
        /// This Shit Requires a Rewrite
        /// </summary>
        public void OnButtonJoin()
        {
            if (canPassAd)
            {
                ClientSend.JoinRoomWithMatchID(matchIDInputField.text.ToUpper());
            }
            else
            {

                ClientSend.JoinRoomWithMatchID(matchIDInputField.text.ToUpper());

                canPassAd = true;
                return;
            }
        }
        //Rewrite
        //Adivery Replacement
        public void OnButtonSearchAndJoinMatch()
        {
            if (!canPassAd)
            {

                searchingMenu.SetActive(true);
                Client.Instance.searching = true;
                ClientSend.FindGame();

                canPassAd = true;
                return;
            }
            searchingMenu.SetActive(true);
            Client.Instance.searching = true;
            ClientSend.FindGame();
        }

        public void UserSignedIn()
        {
            authenticationMenu.SetActive(false);
            loginMenu.SetActive(false);
            signUpMenu.SetActive(false);

            mainMenu.SetActive(true);
            AdMobManager.Instance.RequestBannerAd();
            AdMobManager.Instance.CheckForInterstitial();
            
            EmptyTextInputs();
        }
        private void EmptyTextInputs()
        {
            usernameFieldSignUp.text = string.Empty;
            passwordSignUp.text = string.Empty;
            confirmPasswordSignUp.text = string.Empty;
            emailSignUp.text = string.Empty;
            usernameFieldSignIn.text = string.Empty;
            passwordSignIn.text = string.Empty;
            emailRecovery.text = string.Empty;
            recoveryCode.text = string.Empty;
            passwordRecovery.text = string.Empty;
            confirmPasswordRecovery.text = string.Empty;
            passwordDeletionConfirm.text = string.Empty;
        }
        public void JoiningMatchFailed()
        {
            searchingMenu.SetActive(false);
            ShowMessage("No game found with the given ID.");
        }


        public void OnButtonCancelSearch()
        {
            ClientSend.CancelSearch();

            mainMenu.SetActive(true);

        }

        public void DeactivateConnectingToServer()
        {
            connectingToServer.SetActive(false);
        }
        public void OnButtonPrivacy()
        {
            Application.OpenURL(privacyUrl);
        }

        public void ShowMessage(string message)
        {
            messageBoxText.text = message;
            messageBox.SetActive(true);
        }

        public void GoToLoginMenu()
        {
            if (PlayerPrefs.GetString(Constants.AUTHENTICAION_TOKEN, string.Empty) == string.Empty)
            {
                foreach (var menu in allMenus)
                {
                    menu.SetActive(false);
                }
                authenticationMenu.SetActive(true);
                loginMenu.SetActive(true);
                return;
            }
            string decryptedToken = Encryptor.DecryptString(PlayerPrefs.GetString(Constants.AUTHENTICAION_TOKEN));
            ClientSend.SignInWithToken(decryptedToken);
        }
        public void GoToLoginMenuAfterPasswordReset()
        {
            passwordRecoveryFinalWindow.SetActive(false);
            foreach (var menu in allMenus)
            {
                menu.SetActive(false);
            }
            authenticationMenu.SetActive(true);
            loginMenu.SetActive(true);
        }
        public void GoToLoginMenuAfterFailedAttempt()
        {
            foreach (var menu in allMenus)
            {
                menu.SetActive(false);
            }
            authenticationMenu.SetActive(true);
            loginMenu.SetActive(true);
        }
        /// <summary>
        /// This might Require a rewrite depending on the menus in this game
        /// </summary>
        public void OnButtonLogOut()
        {
            ClientSend.LogOut();
            
            authenticationMenu.SetActive(true);
            mainMenu.SetActive(false);
            loginMenu.SetActive(true);
        }
        public void OnButtonExitApplication()
        {
            Application.Quit();
        }


        public void OnButtonReadPrivacyPolicy()
        {
            //Analytics.Instance.ReadPrivacyPolicyEvent();
        }
        public void OnButtonHostRoom()
        {
            //Analytics.Instance.OnButtonHostEvent();
        }

        public void OnButtonHint()
        {
            //Analytics.instance.OnButtonJoinEvent();
        }

        public void OnButtonDeleteAccount()
        {
            string enteredPassword = passwordDeletionConfirm.text;
            if (enteredPassword == string.Empty)
            {
                ShowMessage("Password field cannot be empty.");
                MessageReceivedUnfreeze?.Invoke();
                return;
            }

            
            ClientSend.DeleteProfile(enteredPassword);
        }
        public void OnButtonRetryConnecting() => ClientConnectionManager.Instance.TryToConnectToServer();
        private void ClearPlayerPrefs()
        {
            PlayerPrefs.SetString(Constants.AUTHENTICAION_TOKEN, string.Empty);
            PlayerPrefs.SetString(Constants.USERNAME,string.Empty);
        }
        public void ShopError()
        {
            shopError.SetActive(true);
        }
    }
}