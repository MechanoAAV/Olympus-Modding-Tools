using Newtonsoft.Json;
using UnityEngine;

[CreateAssetMenu(fileName = "SecEffectSO_", menuName = "Oly/Move/SecondaryEffect")]
public class SecondaryEffectSO : ScriptableObject
{
    [SerializeField] MoveEffects _effects;
    public MoveEffects Effects => _effects;
}

[System.Serializable]
public class SecondaryEffect
{
    [JsonProperty("secDataEffect")]
    [SerializeField] SecondaryEffectSO _effectData;
    [JsonProperty("secDataChance")]
    [Range(0,100)][SerializeField] int chance;
    [JsonProperty("secDataTarget")]
    [SerializeField] MoveTarget target;
    [JsonProperty("secDataAssist")]
    [SerializeField] bool _canTriggerOnAssist;
}