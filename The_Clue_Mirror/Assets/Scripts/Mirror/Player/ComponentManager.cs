using Mirror;
using UnityEngine;

/// <summary>
/// This Class Is Here For Caching References And Stopping Server From GetComponenting All The Time
/// </summary>
public class ComponentManager : NetworkBehaviour
{
    [SerializeField] public PlayerBehaviour playerHandler;
    [SerializeField] public BombPlanterBehaviour bombHandler;
    [SerializeField] public NameHandlerBehaviour playerNameHandler;
    [SerializeField] public VoteHandlerBehaviour playerVoteManager;
    [SerializeField] public ChatBehaviour chatHandler;
    [SerializeField] public KillHandlerBehaviour killManager;
    [SerializeField] public CharacterHandlerBehaviour characterHandler;
    [SerializeField] public VentHandlerBehaviour ventHandler;
    [SerializeField] public RoleHandlerBehaviour roleHandler;
    [SerializeField] public LobbyHandler lobbyHandler;
    [SerializeField] public TaskHandlerBehaviour taskHandler;
    [SerializeField] public DeathBehaviour death;
    [SerializeField] public EndOfGameStatus endOfGameStatus;
    [SerializeField] public LightSabotageHandlerBehaviour lightSabotageHandler;

}
