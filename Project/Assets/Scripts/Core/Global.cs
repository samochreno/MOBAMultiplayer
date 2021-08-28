using UnityEngine;
using UnityEngine.AI;
using MLAPI;

public class Global : MonoBehaviour
{
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerMask _wallLayer;

    private void Awake()
    {
        Global.groundLayer = _groundLayer;
        Global.wallLayer = _wallLayer;
    }

    public static LayerMask groundLayer;
    public static LayerMask wallLayer;
    public static readonly float groundHeight = 5.5f;

    public static float GetPathRemainingDistance(NavMeshAgent navMeshAgent)
    {
        if(navMeshAgent.pathPending || navMeshAgent.pathStatus == NavMeshPathStatus.PathInvalid || navMeshAgent.path.corners.Length == 0) throw new System.Exception();

        float distance = 0.0f;

        for(int i = 0; i < navMeshAgent.path.corners.Length - 1; i += 1)
        {
            distance += Vector3.Distance(navMeshAgent.path.corners[i], navMeshAgent.path.corners[i + 1]);
        }

        return distance;
    }

    public static GameObject GetLocalPlayer()
    {
        return NetworkManager.Singleton.ConnectedClients[NetworkManager.Singleton.LocalClientId].PlayerObject.gameObject;
    }

    public static Player GetLocalPlayerScript()
    {
        return GetLocalPlayer().GetComponent<Player>();
    }

    public static Camera GetLocalPlayerCam()
    {
        return GetLocalPlayerScript().cam;
    }

    public static Vector3 GetLocalPlayerPos()
    {
        return GetLocalPlayer().transform.position;
    }

    public static Transform GetLocalPlayerTransform()
    {
        return GetLocalPlayer().transform;
    }

    public static Vector3 GetCursorToGroundPoint()
    {
        RaycastHit hit;

        if(Physics.Raycast(GetLocalPlayerCam().ScreenPointToRay(Input.mousePosition), out hit, Mathf.Infinity, Global.groundLayer))
        {
            return hit.point;
        }

        throw new System.Exception("Cursor not pointing at ground."); // Neskor fixnut toto tak ze dam pod mapu velky ground na ktory mozes namierit kurzor
    }
}
