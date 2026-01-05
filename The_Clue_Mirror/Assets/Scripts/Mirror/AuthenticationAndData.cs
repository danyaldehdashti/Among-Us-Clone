using Mirror;

public enum AuthenticationStatus
{
    requestedInfo,
    authenticatedSuccess,
    authenticatedFailure,
}
public class ClientData
{

}
public class ClientAuthentication
{
    public string token;
    public AuthenticationStatus authenticationStatus;
    public ClientData clientData;
}
