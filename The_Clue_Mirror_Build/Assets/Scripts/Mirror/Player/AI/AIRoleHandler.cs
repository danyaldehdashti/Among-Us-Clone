using Mirror;

public class AIRoleHandler : RoleHandlerBehaviour
{
    public override bool IsMurderer 
    { 
        get => base.IsMurderer;
        [Server]
        set 
        {
            MurdererHook(IsMurderer, value);
            base.IsMurderer = value;
        }
    }
    public override bool IsDetective 
    {
        get => base.IsDetective;
        [Server]
        set
        {
            DetectiveHook(IsDetective, value);
            base.IsDetective = value;

        }
    }
    public override bool IsVenter
    {
        get => base.IsVenter;
        [Server]
        set
        {
            VenterHook(IsVenter, value);
            base.IsVenter = value;

        }
    }
    public override void MurdererHook(bool oldValue, bool newValue)
    {
        gameObject.layer = 7;
        if (!isServer) return;
        gameObject.AddComponent<MurdererController>();
    }
    public override void DetectiveHook(bool oldValue, bool newValue)
    {
        gameObject.layer = 7;
        if (!isServer) return;
        gameObject.AddComponent<DetectiveController>();

    }
    public override void VenterHook(bool oldValue, bool newValue)
    {
        gameObject.layer = 7;
        if (!isServer) return;
        gameObject.AddComponent<DetectiveController>();
    }
}
