using UnityEngine;
using MLAPI;
using UnityEngine.AI;

public class Player : NetworkBehaviour
{
    // Player
    [HideInInspector] public NavMeshAgent agent;
    private float rotateSpeedMovement = 0.75f;
    private float rotateVelocity;
    [SerializeField] private GameObject walkParticle;
    
    // Camera
    public Camera cam;
    [HideInInspector] public bool camLocked;
    [SerializeField] private Vector3 cameraOffset = new Vector3(9.1f, 14.7f, 0);
    private float camFOV;
    [SerializeField] private float minFOV = 15;
    [SerializeField] private float maxFOV = 55f;
    [SerializeField] private float zoomSpeed = 30f;
    private float mouseScrollInnput;
    [SerializeField] private float camSpeed = 30f;
    private float screenSizeThickness = 10f;
    private Quaternion camRotationLock;
    private Vector3 camPos;


    private void Start()
    {
        if(IsLocalPlayer == false)
        {
            cam.GetComponent<AudioListener>().enabled = false;
            cam.GetComponent<Camera>().enabled = false;
        }
        else if(IsLocalPlayer == true)
        {
            agent = GetComponent<NavMeshAgent>();

            camRotationLock = cam.transform.rotation;
            cam.fieldOfView = maxFOV;
            camFOV = cam.fieldOfView;
            camLocked = true;
            camPos = cam.transform.position;
        }
    }

    private void Update()
    {
        if(IsLocalPlayer == true)
        {
            MovePlayer();
            MoveCamera();
        }
    }

    private void MovePlayer()
    {   
        if(Input.GetKey(Prefs.GetKeyCode("Move")) == false) return;

        if(agent.enabled == false) return;

        var point = Global.GetCursorToGroundPoint();

        var localPlayerPos2D = new Vector2(Global.GetLocalPlayerPos().x, Global.GetLocalPlayerPos().z);
        var point2D = new Vector2(point.x, point.z);

        if(Vector2.Distance(localPlayerPos2D, point2D) < 0.25f) return;

        SetDestination(point);

        if(Input.GetKeyDown(Prefs.GetKeyCode("Move")))
        {
            if(Vector2.Distance(localPlayerPos2D, point2D) < 1f) return;

            var spawnPos = new Vector3(point.x, point.y + 0.5f, point.z);
            var instance = Instantiate(walkParticle, spawnPos, Quaternion.identity);
            instance.transform.Rotate(-90, 0, 0);
        }
    }

    public void SetDestination(Vector3 point)
    {
        agent.SetDestination(point);
        Quaternion rotationToLookAt = Quaternion.LookRotation(point - transform.position);
        var rotationY = Mathf.SmoothDampAngle(transform.eulerAngles.y, rotationToLookAt.eulerAngles.y, ref rotateVelocity, rotateSpeedMovement * Time.deltaTime * 5);
        transform.eulerAngles = new Vector3(0, rotationY, 0);
    }

    private void MoveCamera()
    {
        mouseScrollInnput = Input.GetAxis("Mouse ScrollWheel");

        camFOV -= mouseScrollInnput * zoomSpeed;
        camFOV = Mathf.Clamp(camFOV, minFOV, maxFOV);
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, camFOV, zoomSpeed);

        if(Input.GetKeyDown(Prefs.GetKeyCode("CameraLock")))
        {
            camLocked = !camLocked;
            camPos = cam.transform.position;
        }

        if(camLocked == true)
        {
            Vector3 newPos = transform.position + cameraOffset;
            cam.transform.position = newPos;
        }
        else if(camLocked == false)
        {
            if(Input.mousePosition.y >= Screen.height - screenSizeThickness) camPos.x -= camSpeed * Time.deltaTime;

            if(Input.mousePosition.y <= screenSizeThickness) camPos.x += camSpeed * Time.deltaTime;

            if(Input.mousePosition.x >= Screen.width - screenSizeThickness) camPos.z += camSpeed * Time.deltaTime;

            if(Input.mousePosition.x <= screenSizeThickness) camPos.z -= camSpeed * Time.deltaTime;

            cam.transform.position = camPos;
        }  

        cam.transform.rotation = camRotationLock;
    }
}
