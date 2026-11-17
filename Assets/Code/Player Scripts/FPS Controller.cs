using TMPro;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Progress;

public class FPSController : MonoBehaviour
{
    public GameObject m_GameOverCanvas;

    private enum PlayerStates
    {
        ALIVE = 0,
        DEAD
    }

    private PlayerStates m_PlayerState;

    public Transform m_PitchController;
    public Camera m_Camera;

    private float m_Yaw;
    private float m_Pitch;
    public float m_YawSpeed;
    public float m_PitchSpeed;
    public bool m_InvertedYaw;
    public bool m_InvertedPitch;
    public float m_MinPitch;
    public float m_MaxPitch;
    public float m_Speed;
    private float m_VerticalSpeed;
    public float m_SprintSpeed;
    public float m_JumpSpeed;
    private Vector3 m_Direction;

    [Header("Grab")]
    private bool m_AttachingObject;
    private bool m_ObjectAttached;
    private Rigidbody m_GrabObject;
    public Transform m_GrabTransform;
    public float m_GrabTime = 1.0f;
    public float m_TimeToGrab = 0.8f;
    public float m_MaxGrabDistance;
    public float m_ShootAttackedObjectForce = 20.0f;

    // variable para tener una aseguranza de cuando soltamos el botón para disparar que no 
    private bool m_BufferWhenShootingObject = false;

    // Coyote Time:
    private float m_CoyoteTime = 0.2f;
    private float m_CoyoteTimeCounter;

    Vector3 m_StartPosition;
    Quaternion m_StartRotation;

    CharacterController m_CharacterController;

    [UnitHeaderInspectable("Input")]
    public KeyCode m_LeftKey = KeyCode.A;
    public KeyCode m_RightKey = KeyCode.D;
    public KeyCode m_UpKey = KeyCode.W;
    public KeyCode m_DownKey = KeyCode.S;
    public KeyCode m_JumpKey = KeyCode.Space;
    public KeyCode m_GrabObjetKey = KeyCode.E;
    public KeyCode m_SprintKey = KeyCode.LeftShift;
    public int m_ShootBluePortalButton = 0;
    public int m_ShootOrangePortalButton = 1;
    public KeyCode m_RestartKey = KeyCode.R;

    /*
    [Header("Animations")]
    private Animation m_Animation;
    public AnimationClip m_IdleClip;
    public AnimationClip m_ShootClip;
    */

    public LayerMask m_ShootLayerMask;

    [Header("Portals")]
    public Portal m_BluePortal;
    public Portal m_OrangePortal;
    public float m_MaxShootDistance = 20.0f;
    public float m_TeleportPortalOffset = 1.0f;
    public float m_MaxValidAngle = 40.0f;

    [Header("PortalsPreview")]
    public PortalPreview m_BluePortalPreview;
    public PortalPreview m_OrangePortalPreview;

    [Header("PortalsScrollScale")]
    private float m_ScrollValue;
    public float m_InitialScale = 1.0f;
    public float m_MinScale = 0.5f;
    public float m_MaxScale = 1.5f;
    public float m_ScrollVelocity = 0.4f;

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        m_GameOverCanvas.SetActive(false);

        m_PlayerState = PlayerStates.ALIVE;
        m_StartPosition = transform.position;
        m_StartRotation = transform.rotation;
        m_Yaw = transform.rotation.eulerAngles.y;
        m_Pitch = m_PitchController.eulerAngles.x;
        m_VerticalSpeed = 0;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        m_ScrollValue = m_InitialScale;

        GameController.GetGameController().SetPlayer(this);

        m_CoyoteTimeCounter = 0.0f;
    }

    private void Update()
    {
        if (m_PlayerState == PlayerStates.DEAD)
        {
            if (MustRestart())
                GameController.GetGameController().Restart();
            return;
        }
        float l_MouseX = Input.GetAxis("Mouse X");
        float l_MouseY = Input.GetAxis("Mouse Y");

        if (m_InvertedYaw)
            l_MouseX = -l_MouseX;
        if (m_InvertedPitch)
            l_MouseY = -l_MouseY;

        m_Yaw += l_MouseX * m_YawSpeed * Time.deltaTime;
        m_Pitch += l_MouseY * m_PitchSpeed * Time.deltaTime;

        m_Pitch = Mathf.Clamp(m_Pitch, m_MinPitch, m_MaxPitch);

        transform.rotation = Quaternion.Euler(0.0f, m_Yaw, 0.0f);
        m_PitchController.localRotation = Quaternion.Euler(m_Pitch, 0.0f, 0.0f);

        m_Direction = Vector3.zero;
        Vector3 l_Right = transform.right;
        Vector3 l_Forward = transform.forward;

        l_Right.y = 0.0f;
        l_Forward.y = 0.0f;
        l_Right.Normalize();
        l_Forward.Normalize();

        if (Input.GetKey(m_RightKey))
            m_Direction = transform.right;
        else if (Input.GetKey(m_LeftKey))
            m_Direction = -transform.right;

        if (Input.GetKey(m_UpKey))
            m_Direction += transform.forward;
        else if (Input.GetKey(m_DownKey))
            m_Direction -= transform.forward;

        float l_Speed = m_Speed;
        if (Input.GetKey(m_SprintKey))
            l_Speed = m_SprintSpeed;

        if (Input.GetKeyDown(m_JumpKey) && m_CoyoteTimeCounter > 0)
        {
            m_VerticalSpeed = m_JumpSpeed;
            m_CoyoteTimeCounter = 0;
        }

        m_VerticalSpeed = m_VerticalSpeed + Physics.gravity.y * Time.deltaTime;

        m_Direction.Normalize();
        Vector3 l_Direction = m_Direction * l_Speed * Time.deltaTime;
        l_Direction.y = m_VerticalSpeed * Time.deltaTime;
        CollisionFlags l_CollisionFlags = m_CharacterController.Move(l_Direction);
        if ((l_CollisionFlags & CollisionFlags.CollidedBelow) != 0)
            m_VerticalSpeed = 0.0f;
        else if ((l_CollisionFlags & CollisionFlags.CollidedAbove) != 0 && m_VerticalSpeed > 0.0f)
            m_VerticalSpeed = 0.0f;

        // Update Coyote Time counter
        if (m_CharacterController.isGrounded)
            m_CoyoteTimeCounter = m_CoyoteTime; // Reset counter when grounded
        else if (m_CoyoteTimeCounter > 0)
            m_CoyoteTimeCounter -= Time.deltaTime; // Decrease counter when in the air
        
        if (CanShoot())
        {
            // Preview
            if (MustShowBlue())
                ShowPortalPreview(m_BluePortalPreview);
            else if (MustShowOrange())
                ShowPortalPreview(m_OrangePortalPreview);
            
            // Shoot
            if (MustShootBlue())
            {
                m_BluePortalPreview.gameObject.SetActive(false);
                Shoot(m_BluePortal);
            }
            else if (MustShootOrange())
            {
                m_OrangePortalPreview.gameObject.SetActive(false);
                Shoot(m_OrangePortal);
            }
        }

        if (CanGrabObject())
            GrabObject();

        UpdateAttachingObject();
        UpdateAttachedObject();
        UpdatePortalsScale();
    }

    private void UpdatePortalsScale()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            m_ScrollValue += scroll * m_ScrollVelocity;
            m_ScrollValue = Mathf.Clamp(m_ScrollValue, m_MinScale, m_MaxScale);
        }
    }

    private bool MustRestart()
    {
        return Input.GetKey(m_RestartKey);
    }

    bool CanGrabObject()
    {
        return Input.GetKeyDown(m_GrabObjetKey) && !m_AttachingObject && !m_ObjectAttached;
    }

    void GrabObject()
    {
        Ray l_Ray = m_Camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.0f));
        if (Physics.Raycast(l_Ray, out RaycastHit l_RaycastHit, m_MaxGrabDistance, m_ShootLayerMask.value))
        {
            if (l_RaycastHit.collider.CompareTag("Cube"))
                GrabObject(l_RaycastHit.collider);
            else if (l_RaycastHit.collider.CompareTag("RefractionCube"))
                GrabObject(l_RaycastHit.collider);
            else if (l_RaycastHit.collider.CompareTag("Turret"))
                GrabObject(l_RaycastHit.collider);
        }
    }
    void GrabObject(Collider _Collider)
    {
        m_GrabObject = _Collider.GetComponent<Rigidbody>();
        m_GrabObject.isKinematic = true;
        m_AttachingObject = true;
        m_GrabObject.transform.SetParent(m_GrabTransform);
        m_GrabTime = Time.time;
    }

    void UpdateAttachingObject()
    {
        if (m_AttachingObject)
        {
            float l_DiffTime = Time.time - m_GrabTime;
            float l_Pct = Mathf.Min(1.0f, l_DiffTime / m_TimeToGrab);
            m_GrabObject.transform.position = Vector3.Lerp(m_GrabObject.transform.position, m_GrabTransform.position, l_Pct);
            m_GrabObject.transform.rotation = Quaternion.Lerp(m_GrabObject.transform.rotation, m_GrabTransform.rotation, l_Pct);

            if (l_Pct == 1.0f)
            {
                m_AttachingObject = false;
                m_ObjectAttached = true;
            }
        }
    }

    void UpdateAttachedObject()
    {
        if (m_ObjectAttached)
        {
            if (Input.GetKeyUp(m_GrabObjetKey))
                ThrowAttackedObject(0.0f);
            else if (Input.GetMouseButtonDown(m_ShootBluePortalButton))
            {
                m_BufferWhenShootingObject = true;
                ThrowAttackedObject(m_ShootAttackedObjectForce);
            }
        }
    }

    void ThrowAttackedObject(float Force)
    {
        m_GrabObject.isKinematic = false;
        m_GrabObject.linearVelocity = m_PitchController.forward * Force;
        m_GrabObject.transform.SetParent(null);
        m_ObjectAttached = false;
    }

    private bool CanShoot()
    {
        if (m_AttachingObject || m_ObjectAttached)
            return false;
        return true;
    }

    private bool MustShowBlue()
    {
        return Input.GetMouseButton(m_ShootBluePortalButton);
    }

    private bool MustShowOrange()
    {
        return Input.GetMouseButton(m_ShootOrangePortalButton);
    }

    private bool MustShootBlue()
    {
        if (Input.GetMouseButtonUp(m_ShootBluePortalButton))
        {
            if (m_BufferWhenShootingObject)
            {
                m_BufferWhenShootingObject = false;
                return false;
            }
            else return true;
        }
            
        return false;
    }

    private bool MustShootOrange()
    {
        return Input.GetMouseButtonUp(m_ShootOrangePortalButton);
    }

    private void ShowPortalPreview(PortalPreview _PortalPreview)
    {
        Ray l_Ray = m_Camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.0f));
        if (Physics.Raycast(l_Ray, out RaycastHit l_RaycastHit, m_MaxShootDistance, m_ShootLayerMask.value))
        {
            _PortalPreview.transform.localScale = new Vector3(m_ScrollValue, m_ScrollValue, m_ScrollValue);
            if (_PortalPreview.IsValidPosition(l_RaycastHit.point, l_RaycastHit.normal))
                _PortalPreview.gameObject.SetActive(true);
            else
                _PortalPreview.gameObject.SetActive(false);
        }
        else
            _PortalPreview.gameObject.SetActive(false);
    }

    private void Shoot(Portal _Portal)
    {
        SetShootWeaponAnimation();
        Ray l_Ray = m_Camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.0f));
        if (Physics.Raycast(l_Ray, out RaycastHit l_RaycastHit, m_MaxShootDistance, m_ShootLayerMask.value))
        {
            _Portal.transform.localScale = new Vector3(m_ScrollValue, m_ScrollValue, m_ScrollValue);
            if (_Portal.IsValidPosition(l_RaycastHit.point, l_RaycastHit.normal))
                _Portal.gameObject.SetActive(true);
            else
                _Portal.gameObject.SetActive(false);
        }
        else
            _Portal.gameObject.SetActive(false);
    }

    private void SetShootWeaponAnimation()
    {
        return;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Deadzone"))
            Kill();
        else if (other.CompareTag("Portal"))
        {
            Portal l_Portal = other.GetComponent<Portal>();
            if (CanTeleport(l_Portal))
                Teleport(l_Portal);
        }
        else if (other.CompareTag("CompanionSpawner"))
        {
            other.GetComponent<CompanionSpawner>().Execute();
        }
        else if (other.CompareTag("CheckPoint"))
        {
            m_StartPosition = other.transform.position;
            other.gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // nothing here RN
    }

    bool CanTeleport(Portal _Portal)
    {
        if (!_Portal.m_MirrorPortal.gameObject.activeSelf)
            return false;

        float l_MaxDotAngle = Mathf.Cos(m_MaxValidAngle*Mathf.Deg2Rad);
        float l_DotAngle = Vector3.Dot(-m_Direction, _Portal.transform.forward);
        return l_DotAngle >= l_MaxDotAngle;
    }
    void Teleport(Portal _Portal)
    {
        Vector3 l_WorldPosition = transform.position + m_Direction * m_TeleportPortalOffset;
        Vector3 l_WorldForward = transform.forward;
        Vector3 l_LocalPosition = _Portal.m_OtherPortalTransform.InverseTransformPoint(l_WorldPosition);
        Vector3 l_LocalForward = _Portal.m_OtherPortalTransform.InverseTransformDirection(l_WorldForward);

        m_CharacterController.enabled = false;
        transform.position = _Portal.m_MirrorPortal.transform.TransformPoint(l_LocalPosition);
        transform.forward = _Portal.m_MirrorPortal.transform.TransformDirection(l_LocalForward);
        m_Yaw = transform.rotation.eulerAngles.y;
        m_Direction = Vector3.zero;
        m_CharacterController.enabled = true;

        this.gameObject.transform.localScale = _Portal.m_MirrorPortal.transform.localScale;
    }

    void Kill()
    {
        m_GameOverCanvas.SetActive(true);

        if (m_PlayerState == PlayerStates.DEAD)
            return;

        /* StartCoroutine(GameController.GetGameController().GetFade().FadeIn(() => {
            GameController.GetGameController().GetFade().gameObject.SetActive(false);
            GameController.GetGameController().Restart();
        })); */

        m_PlayerState = PlayerStates.DEAD;
    }

    public void OnLaser()
    {
        Kill();
    }

    public void Restart()
    {
        m_CharacterController.enabled = false;
        transform.position = m_StartPosition;
        transform.rotation = m_StartRotation;
        m_CharacterController.enabled = true;

        m_PlayerState = PlayerStates.ALIVE;

        m_GameOverCanvas.SetActive(false);
    }
}
