using UnityEngine;

public class DestroyFromStart : MonoBehaviour
{
    [SerializeField] private float timer;

    private void Start()
    {
        Destroy(gameObject, timer);
    }
}
