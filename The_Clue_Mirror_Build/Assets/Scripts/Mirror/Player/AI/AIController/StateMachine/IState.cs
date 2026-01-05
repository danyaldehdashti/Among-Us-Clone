public interface IState
{

    void Tick();
    void OnEnter();
    void OnExit();
}
public interface IStateUnityMessages
{
    void OnEnable();
    void OnDisable();
    void OnStart();
}