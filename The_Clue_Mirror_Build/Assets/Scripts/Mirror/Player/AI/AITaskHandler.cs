
public class AITaskHandler : TaskHandlerBehaviour
{
    private IAIFinishTask _aIFinishTask;

    public IAIFinishTask AIFinishTask { get => _aIFinishTask; set => _aIFinishTask = value; }

    public void FinishTaskForAI() => AIFinishTask.ActOnTask();

}

