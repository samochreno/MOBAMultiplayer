using UnityEngine;
using MLAPI;

public class MenuScript : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;

    public void Host()
    {
        NetworkManager.Singleton.StartHost();
        menuPanel.SetActive(false);
    }

    public void Join()
    {
        NetworkManager.Singleton.StartClient();
        menuPanel.SetActive(false);
    }
}
