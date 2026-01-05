using System;
using System.Collections;
using The_Clue.Networking;
using The_Clue.Utils;
using UnityEngine;

namespace The_Clue
{
    public partial class UIManager 
    {
        public event Action MessageReceivedUnfreeze;
        private void SetupEventsCallbacks()
        {
            ClientHandle.OnMessageReceived += ClientHandle_OnMessageReceived;
            ClientHandle.OnSignInSuccess += ClientHandle_OnSignInSuccess;
            ClientHandle.OnSignUpSuccess += ClientHandle_OnSignUpSuccess;
            ClientHandle.OnWelcomeReceived += ClientHandle_OnWelcomeReceived;
            Client.Instance.OnConnectionStatus += Instance_OnConnectionStatus;
            ClientHandle.OnCustomMessageRecieved += ClientHandle_OnCustomMessageRecieved;

            ClientConnectionManager.Instance.OnConnectionStatusChange += OnConnectionStatusChanged;
        }
        private void OnConnectionStatusChanged(ConnectionStatusDTO obj)
        {
            MessageReceivedUnfreeze?.Invoke();
            if (obj.IsTempDisconnected)
            {
                ReconnectingAnimation.SetActive(true);

                return;
            }

            ReconnectingAnimation.SetActive(false);
            if (obj.IsFailed)
            {
                ConnectionFailedWindow.SetActive(true);
                return;
            }
            if (obj.IsConnected)
            {

                if (PlayerPrefs.GetString(Constants.AUTHENTICAION_TOKEN, string.Empty) == string.Empty &&
                    Client.Instance.IsLoggedIn == false)
                {
                    GoToLoginMenu();
                    return;
                }
                if (Client.Instance.IsLoggedIn)
                {
                    GotoMainMenu();
                    return;
                }
                string decryptedToken = Encryptor.DecryptString(PlayerPrefs.GetString(Constants.AUTHENTICAION_TOKEN));

                ClientSend.SignInWithToken(decryptedToken);
                return;
            }
        }

        private void RelinquishEvents()
        {
            ClientHandle.OnMessageReceived -= ClientHandle_OnMessageReceived;
            ClientHandle.OnSignInSuccess -= ClientHandle_OnSignInSuccess;
            ClientHandle.OnSignUpSuccess -= ClientHandle_OnSignUpSuccess;
            ClientHandle.OnWelcomeReceived -= ClientHandle_OnWelcomeReceived;
            Client.Instance.OnConnectionStatus -= Instance_OnConnectionStatus;
            ClientHandle.OnCustomMessageRecieved -= ClientHandle_OnCustomMessageRecieved;

            ClientConnectionManager.Instance.OnConnectionStatusChange -= OnConnectionStatusChanged;
        }
        private void ClientHandle_OnCustomMessageRecieved(string message) => ShowMessage(message);
        /// <summary>
        /// This is for general connection, nothing happens here
        /// </summary>
        /// <param name="isConnected"></param>
        private void Instance_OnConnectionStatus(bool isConnected)
        {
            MessageReceivedUnfreeze?.Invoke();
        }

        private void ClientHandle_OnWelcomeReceived()
        {
            MessageReceivedUnfreeze?.Invoke();
            DeactivateConnectingToServer();
            GoToLoginMenu();
        }

        private void ClientHandle_OnSignUpSuccess()
        {
            MessageReceivedUnfreeze?.Invoke();
            ShowMessage("You signed up successfully.");


            
            UserSignedIn();

        }

        private void ClientHandle_OnSignInSuccess()
        {
            MessageReceivedUnfreeze?.Invoke();
            
            ShowMessage("You signed in successfully.");

            UserSignedIn();
        }


        private void ClientHandle_OnMessageReceived(Message message)
        {
            MessageReceivedUnfreeze?.Invoke();
            switch (message)
            {
                #region SignUp/SignIn
                case (Message.SignUpFailureRepeatedName):
                    ShowMessage("This username is taken, choose another.");
                    return;
                case (Message.LoginFailureWrongCredentials):
                    ShowMessage("Password confirmation failed. Make sure you type the password correctly.");
                    return;
                case (Message.LoginFailureNoUserFoundWithGivenInfo):
                    ShowMessage("Wrong Credentials.");
                    GoToLoginMenuAfterFailedAttempt();//Why is this here?
                    return;
                case (Message.LoginFailureDuplicateLogin)://Replace The Flow Of This Operation
                                                          //This Message won't show up anymore

                    return;
                case (Message.SignUpFailureRepeatedEmail):
                    ShowMessage("This Email is already signed up. Have you forgotten your password?");
                    return;
                #endregion
                #region ResetPassword
                case (Message.ResetPasswordEmailSent):
                    ShowMessage("Password recovery email sent. Check your inbox, if it's not there check your spam folder.");
                    EnablePasswordChoosing();
                    return;
                case (Message.NoUserWithEmailInTheDatabase):
                    ShowMessage("There's no account associated with thsi email.");
                    GoToLoginMenuAfterFailedAttempt();
                    return;
                case (Message.MultipleResetPasswordRequests):
                    ShowMessage("The reset password request is received. please stay patient.");
                    GoToLoginMenuAfterFailedAttempt();
                    return;
                case (Message.ResetPasswordEmailFailure):
                    ShowMessage("Reset password request has failed, please try again.");
                    GoToLoginMenuAfterFailedAttempt();
                    //How Does This Happen?
                    return;
                case (Message.ResetPasswordKeyMissing):
                    ShowMessage("No password reset is registered for this account/email.");
                    return;
                case (Message.ResetPasswordValueMismatch):
                    ShowMessage("Wrong Code or Code Expired, please make sure you type the correct code.");
                    return;
                case (Message.ResetPasswordSuccesful):
                    ShowMessage("Reset password succesful. You can login with the new password.");
                    GoToLoginMenuAfterPasswordReset();
                    return;
                case Message.NoMatchFoundWithGivenID:
                    MessageReceivedUnfreeze?.Invoke();
                    JoiningMatchFailed();
                    break;
                case Message.LoggedOutSuccessful:
                    ShowMessage("You have been logged out.");
                    ClearPlayerPrefs();
                    waitingMenu.SetActive(false);
                    GoToLoginMenu();
                    break;
                case Message.DeleteAccountSuccessful:
                    ShowMessage("Your account has been deleted.");
                    ClearPlayerPrefs();
                    waitingMenu.SetActive(false);
                    GoToLoginMenu();
                    break;

                case Message.AccountDeletionFailureWrongPassword:
                    ShowMessage("Wrong credentials.");
                    waitingMenu.SetActive(false);
                    GotoMainMenu();
                    break;
                case Message.LoginWithTokenFailed:
                    PlayerPrefs.SetString(Constants.AUTHENTICAION_TOKEN, string.Empty);
                    GoToLoginMenu();
                    break;

                    #endregion
            }
        }
    }
}