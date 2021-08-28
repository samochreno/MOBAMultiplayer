using UnityEngine;

public class Prefs : MonoBehaviour
{
    public static bool GetQuickCast()
    {
        return false;
    }

    public static KeyCode GetKeyCode(string keyName)
    {
        switch(keyName)
        {
            case "Ability1":
                return KeyCode.Q;
            case "Ability2":
                return KeyCode.W;
            case "Ability3":
                return KeyCode.E;
            case "Ability4":
                return KeyCode.R;
            case "Ability5":
                return KeyCode.D;
            case "Ability6":
                return KeyCode.F;
            case "CameraLock":
                return KeyCode.Space;
            case "Move":
                return KeyCode.Mouse1;
            default:
                throw new System.Exception("Invalid key name.");
        }
    }
}
