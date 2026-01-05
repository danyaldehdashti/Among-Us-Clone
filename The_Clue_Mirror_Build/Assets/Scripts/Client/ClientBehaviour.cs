
using UnityEngine;
/// <summary>
/// Calls Awake, And Makes Sure if the game is supposed to be running in Client Mode
/// If you wanna call Awake On It, Call base.Awake
/// </summary>
public class ClientBehaviour : MonoBehaviour
{
    public virtual void Awake()
    {

        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {

            if (args[i] == "-MirrorBuild")
            {
                Destroy(gameObject);
                return;
            }
        }
    }
}
