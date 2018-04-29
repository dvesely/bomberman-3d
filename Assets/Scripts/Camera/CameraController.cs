using UnityEngine;
using System.Collections;
using System;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{

    const float DEAD_CAMERA_DISTANCE_BY_PLAYER = 5f;

    static readonly Vector3 FIRST_PERSON_POSITION = new Vector3(0f, .7f, .1f);
    static readonly Vector3 DEAD_CAMERA_POSITION = new Vector3(0f, 1f, -1.5f);
    //public enum RotationAxes { MouseXAndY = 0, MouseX = 1, MouseY = 2 }
    //public RotationAxes axes = RotationAxes.MouseXAndY;
    public float mouseSensitivity = 5F;
    public float keyboardSensitivity = 10f;
    public float minimumX = -300f;
    public float maximumX = 360F;
    public float minimumY = -60F;
    public float maximumY = 60F;

    private Camera camera;
    private Camera mainCamera;
    private GamePlayer gamePlayer;
    private Transform transformToRotate;
    private SkinnedMeshRenderer playerBody;

    private float rotationY = 0f;

    private bool canRotate;
    private bool controlWithKeyboard;
    private float sensitivity;

    void Awake()
    {
        // Make the rigid body not change rotation
        //Rigidbody rigidbody = GetComponent<Rigidbody>();
        //if (rigidbody)
        //    rigidbody.freezeRotation = true;        
        SwitchToKeyboard();
        camera = GetComponent<Camera>();
        gamePlayer = GetComponentInParent<GamePlayer>();
        if (gamePlayer == null)
            throw new System.NullReferenceException(string.Format("{0} neni potomkem '{1}'.", GetType(), typeof(GamePlayer)));
    }

    private void OnEnable()
    {
        gamePlayer.OnChangeIsDead += OnPlayerChangeDeadState;
    }

    private void OnDisable()
    {
        gamePlayer.OnChangeIsDead -= OnPlayerChangeDeadState;
    }

    private void ToggleKeyboardAndMouse()
    {
        SwitchToKeyboard(!controlWithKeyboard);
    }

    private void SwitchToKeyboard()
    {
        SwitchToKeyboard(true);
    }

    private void SwitchToKeyboard(bool switchToKeyboard)
    {
        controlWithKeyboard = switchToKeyboard;
        sensitivity = switchToKeyboard ? keyboardSensitivity / 10 : mouseSensitivity;
    }

    private void SwitchToMouse()
    {
        SwitchToKeyboard(false);
    }

    private void Start()
    {
        if (gamePlayer.isLocalPlayer)
            InitLocal();
        else
            InitRemote();
    }

    private void InitLocal()
    {
        transform.localPosition = FIRST_PERSON_POSITION;

        //Layer.SetLayerRecursively(gamePlayer.gameObject, LayerEnum.LocalPlayer);
        gamePlayer.SetLayerForPlayerAndCamera(LayerEnum.LocalPlayer);

        canRotate = true;
        transformToRotate = gamePlayer.transform;
    }

    private void InitRemote()
    {
        gamePlayer.SetLayerForPlayerAndCamera(LayerEnum.RemotePlayer);
    }

    private void OnPlayerChangeDeadState(bool isDead)
    {
        if (isDead)
        {
            StartCoroutine(ChangeCameraPosition());
        }
        else
        {
            SetFirstPersonView();
        }
    }

    private void RenderPlayerBody(bool value)
    {
        if (value)
            camera.cullingMask = Layer.EVERYTHING_LAYER_MASK;
        else
            camera.cullingMask = Layer.ExcludeLayer(LayerEnum.LocalPlayer);
    }

    private IEnumerator ChangeCameraPosition()
    {
        canRotate = false;
        var target = DEAD_CAMERA_POSITION;
        var distance = GetDistanceFromPlayer();

        Vector3 newPosition, currentPos;
        RenderPlayerBody(true);
        do
        {
            yield return new WaitForEndOfFrame();

            currentPos = transform.localPosition;

            transform.localPosition = newPosition = Vector3.MoveTowards(currentPos, new Vector3(0, target.y, -target.z), Time.deltaTime);

            transform.LookAt(gamePlayer.transform);

        } while (newPosition != currentPos);
    }

    public void SetFirstPersonView()
    {
        StopAllCoroutines();
        transform.rotation = gamePlayer.transform.rotation;
        transform.localPosition = FIRST_PERSON_POSITION;
        RenderPlayerBody(false);
        canRotate = true;
    }

    void Update()
    {
        if (!gamePlayer.isLocalPlayer && !camera.enabled || !canRotate)
            return;

        if (Input.GetKeyDown(Keymap.SwitchKeyboardAndMouse))
            ToggleKeyboardAndMouse();

        if (GameGUI.IsOpenGameMenu)
            return;

        if (!gamePlayer.CanRotateWithCamera)
            return;

            /*
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {//view camera
                mainCamera.enabled = false;
                playerCamera.enabled = true;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {//player camera
                mainCamera.enabled = true;
                playerCamera.enabled = false;
                transform.localEulerAngles = Vector3.zero;
            }*/


            if (controlWithKeyboard)
            KeyboardRotation();
        else
            MouseRotation();


        /*if (axes == RotationAxes.MouseXAndY)
        {
            float rotationX = transform.localEulerAngles.y + Input.GetAxis("Mouse X") * sensitivityX;

            rotationY += Input.GetAxis("Mouse Y") * sensitivityY;
            rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);

            playerCamera.transform.localEulerAngles = new Vector3(-rotationY, rotationX, 0);            
        }
        else if (axes == RotationAxes.MouseX)
        {
            playerCamera.transform.Rotate(0, Input.GetAxis("Mouse X") * sensitivityX, 0);            
        }
        else
        {
            rotationY += Input.GetAxis("Mouse Y") * sensitivityY;            
            rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);

            playerCamera.transform.localEulerAngles = new Vector3(-rotationY, transform.localEulerAngles.y, 0);
        }*/
        //transform.Rotate(0, Input.GetAxis("Mouse X") * sensitivityX, 0);
    }

    private void MouseRotation()
    {
        SetCameraRotation(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    }

    private float GetDistanceFromPlayer()
    {
        return Vector3.Distance(Vector3.zero, transform.localPosition - FIRST_PERSON_POSITION);
    }

    private void KeyboardRotation()
    {
        var x = 0;
        var y = 0;

        if (Input.GetKey(Keymap.CameraLeft))
            x = -1;
        else if (Input.GetKey(Keymap.CameraRight))
            x = 1;

        if (Input.GetKey(Keymap.CameraUp))
            y = 1;
        else if (Input.GetKey(Keymap.CameraDown))
            y = -1;

        SetCameraRotation(x, y);
    }

    private void SetCameraRotation(float x, float y)
    {
        rotationY += y * sensitivity;
        rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);

        transform.localEulerAngles = new Vector3(-rotationY, 0, 0);
        transformToRotate.Rotate(new Vector3(0, x * sensitivity, 0));
    }
}
