using UnityEngine;

public class Ability : ScriptableObject
{
    // public AbilityType type;
    public string abilityName;
    public float cooldown;
    public float fullActiveTime;

    public virtual void Activate() {}

    public virtual void StartCooldown() {}
}
