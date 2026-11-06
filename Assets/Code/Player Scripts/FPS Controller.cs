using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

public class FPSController : MonoBehaviour
{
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
    public KeyCode m_SprintKey = KeyCode.LeftShift;
    public int m_ShootBluePortalButton = 0;
    public int m_ShootOrangePortalButton = 1;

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

    [Header("PortalsPreview")]
    public PortalPreview m_BluePortalPreview;
    public PortalPreview m_OrangePortalPreview;

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        m_StartPosition = transform.position;
        m_StartRotation = transform.rotation;
        m_Yaw = transform.rotation.eulerAngles.y;
        m_Pitch = m_PitchController.eulerAngles.x;
        m_VerticalSpeed = 0;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        // GameController.GetGameController().SetPlayer(this);

        m_CoyoteTimeCounter = 0.0f;
    }

    private void Update()
    {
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

        Vector3 l_Direction = Vector3.zero;
        Vector3 l_Right = transform.right;
        Vector3 l_Forward = transform.forward;

        l_Right.y = 0.0f;
        l_Forward.y = 0.0f;
        l_Right.Normalize();
        l_Forward.Normalize();

        if (Input.GetKey(m_RightKey))
            l_Direction = transform.right;
        else if (Input.GetKey(m_LeftKey))
            l_Direction = -transform.right;

        if (Input.GetKey(m_UpKey))
            l_Direction += transform.forward;
        else if (Input.GetKey(m_DownKey))
            l_Direction -= transform.forward;

        float l_Speed = m_Speed;
        if (Input.GetKeyDown(m_SprintKey))
            l_Speed = m_SprintSpeed;

        if (Input.GetKeyDown(m_JumpKey) && m_CoyoteTimeCounter > 0)
        {
            m_VerticalSpeed = m_JumpSpeed;
            m_CoyoteTimeCounter = 0;
        }

        m_VerticalSpeed = m_VerticalSpeed + Physics.gravity.y * Time.deltaTime;

        l_Direction.Normalize();
        l_Direction = l_Direction * l_Speed * Time.deltaTime;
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
    }

    private bool CanShoot()
    {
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
        return Input.GetMouseButtonUp(m_ShootBluePortalButton);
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
    }

    private void OnTriggerExit(Collider other)
    {
        // nothing here RN
    }

    void Kill()
    {
        /* StartCoroutine(GameController.GetGameController().GetFade().FadeIn(() => {
            GameController.GetGameController().GetFade().gameObject.SetActive(false);
            GameController.GetGameController().Restart();
        })); */
    }

    public void Restart()
    {
        m_CharacterController.enabled = false;
        transform.position = m_StartPosition;
        transform.rotation = m_StartRotation;
        m_CharacterController.enabled = true;
    }
}
