public enum SceneEnum
{
    fivePlayerClassic,
    tenPlayerClassic,
    lobbyClassic
}
public static class SceneChecker 
{
    private static string FivePlayerClassicName = "Light Test";
    private static string TenPlayerClassicName = "Classic10";
    private static string LobbyClassicName = "Lobby";

    public static SceneEnum CheckSceneType(string sceneName)
    {
        if (sceneName == FivePlayerClassicName) return SceneEnum.fivePlayerClassic;
        if (sceneName == TenPlayerClassicName) return SceneEnum.tenPlayerClassic;
        if (sceneName == LobbyClassicName) return SceneEnum.lobbyClassic;
        throw new System.InvalidProgramException("The Scene Names Are Not Set Correctly");

    }
}
