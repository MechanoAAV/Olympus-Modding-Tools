using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "MoveSwitch", menuName = "Oly/Move/MoveEffectors/Switch")]
public class MoveSwitch : MoveEffectBase
{
    public bool self = true;
    public bool random;
    public bool passStats;
}