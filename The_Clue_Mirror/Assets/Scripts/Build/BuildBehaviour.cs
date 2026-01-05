
using UnityEngine;

public class BuildBehaviour : MonoBehaviour
{
    public virtual void Awake()
    {
        bool foundArgument = false;

        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {

            if (args[i] == "-MirrorBuild")
            {
                foundArgument = true;
            }
        }
        if (!foundArgument)
        {
            Destroy(gameObject);

        }
    }
}