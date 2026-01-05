using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="New RolePickRule",menuName ="RolePickRule")]
public class RolePickRule : ScriptableObject
{
    public int countOfPlayers;

    public int countOfMurderers;
    public int countOfVenters;
}
