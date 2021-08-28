using UnityEngine;
using MLAPI;
using TMPro;
using UnityEngine.UI;
using MLAPI.NetworkVariable;

public class AbilityHolder : NetworkBehaviour
{
    private enum AbilityState
    {
        Ready,
        Active,
        Cooldown
    }

    [System.Serializable]
    private class Holder
    {
        // Mechanics
        [HideInInspector] public int ID;
        public Ability ability;
        [HideInInspector] public NetworkVariableFloat cooldownTime;
        [HideInInspector] public NetworkVariableFloat activeTime;
        [HideInInspector] public NetworkVariableInt state;

        // UI
        public Image imageLight;
        public Image imageDark;
        public Image activeFrame;
        public TextMeshProUGUI bindText;
        public TextMeshProUGUI countdownText;
    }

    [SerializeField] private Holder[] holders;
    private Color32 lightColor = new Color32(255, 255, 255, 255);
    private Color32 darkColor = new Color32(129, 129, 129, 255);
    public GameObject uiObject;

    private void Start()
    {
        if(IsLocalPlayer == false)
        {
            uiObject.SetActive(false);
        }
        else if(IsLocalPlayer == true)
        {
            for(int i = 0; i < holders.Length; i += 1)
            {
                holders[i].ID = i;
                holders[i].state.Value = (int)AbilityState.Ready;
            }
            
            RefreshBindText();
        }
    }

    private void Update()
    {
        if(IsLocalPlayer == false) return;

        UpdateAbilities();
        UpdateUI();
    }

    private void UpdateAbilities()
    {
        foreach(var holder in holders)
        {
            switch(holder.state.Value)
            {
                case (int)AbilityState.Ready:

                    if(Input.GetKeyDown(Prefs.GetKeyCode("Ability" + (holder.ID + 1).ToString())))
                    {
                        ActivateAbility(holder.ID);
                    }
                    break;

                case (int)AbilityState.Active:
                    
                    if(holder.activeTime.Value > 0) 
                    {
                        holder.activeTime.Value -= Time.deltaTime;
                    }
                    else
                    {
                        holder.activeTime.Value = 0;
                        holder.state.Value = (int)AbilityState.Cooldown;
                        holder.cooldownTime.Value = holder.ability.cooldown;
                        holder.ability.StartCooldown();
                    }
                    break;

                case (int)AbilityState.Cooldown:

                    if(holder.cooldownTime.Value > 0) 
                    {
                        holder.cooldownTime.Value -= Time.deltaTime;
                    }
                    else
                    {
                        holder.cooldownTime.Value = 0;
                        holder.state.Value = (int)AbilityState.Ready;
                    }
                    break;
            }
        }
    }

    private void ActivateAbility(int abilityID)
    {
        var holder = holders[abilityID];

        if(holder.ability.fullActiveTime > 0)
        {
            holder.ability.Activate();
            holder.state.Value = (int)AbilityState.Active;
            holder.activeTime.Value = holder.ability.fullActiveTime;
        }
        else if(holder.ability.fullActiveTime == 0)
        {
            holder.ability.Activate();
            holder.state.Value = (int)AbilityState.Cooldown;
            holder.cooldownTime.Value = holder.ability.cooldown;
        }
    }

    private void UpdateUI()
    {
        foreach(var holder in holders)
        {
            if(holder.state.Value == (int)AbilityState.Ready)
            {
                holder.countdownText.SetText(string.Empty);
                holder.imageLight.color = lightColor;
                holder.imageDark.fillAmount = 0f;
                holder.activeFrame.enabled = false;
            }
            else if(holder.state.Value == (int)AbilityState.Active)
            {
                holder.countdownText.SetText(string.Empty);
                holder.imageLight.color = lightColor;
                holder.activeFrame.enabled = true;
            }
            else if(holder.state.Value == (int)AbilityState.Cooldown)
            {
                holder.activeFrame.enabled = false;
                holder.imageLight.color = darkColor;
                holder.imageDark.fillAmount = holder.cooldownTime.Value / holder.ability.cooldown;

                if(holder.cooldownTime.Value >= 1)
                {
                    holder.countdownText.SetText(((int)holder.cooldownTime.Value).ToString());
                }
                else if(holder.cooldownTime.Value < 1)
                {
                    holder.countdownText.SetText(holder.cooldownTime.Value.ToString("f1"));
                }
            }
        }
    }

    private void RefreshBindText()
    {
        foreach(var holder in holders)
        {
            holder.bindText.SetText((Prefs.GetKeyCode("Ability" + (holder.ID + 1).ToString())).ToString());
        }
    }
}
