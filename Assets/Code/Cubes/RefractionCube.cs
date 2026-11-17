using UnityEngine;

public class RefractionCube : MonoBehaviour
{
    private Vector3 m_InitialPosition;
    private Quaternion m_InitialRotation;

    public LineRenderer m_Laser;
    bool m_DisableLaserOrNectFrame = true;
    public float m_MaxDistance = 50;
    public LayerMask m_LaserLayerMask;
    public LayerMask m_PlayerLayerMask;

    public float m_MaxValidAngle = 40.0f;
    Rigidbody m_Rigidbody;
    public float m_TeleportPortalOffset = 1.0f;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_InitialPosition = transform.position;
        m_InitialRotation = transform.rotation;
    }

    private void Start()
    {
        GameController.GetGameController().AddRefractionCube(this);
    }

    private void Update()
    {
        if (m_Laser.gameObject.active)
        {
            Vector3 l_Position = Vector3.forward * m_MaxDistance;

            Ray l_Ray = new Ray(m_Laser.transform.position, m_Laser.transform.forward);

            if (m_Laser.enabled)
            {
                if (Physics.Raycast(l_Ray, out RaycastHit l_RaycastPlayerHit, m_MaxDistance, m_PlayerLayerMask.value, QueryTriggerInteraction.Ignore))
                {
                    if (l_RaycastPlayerHit.collider.CompareTag("Turret"))
                        l_RaycastPlayerHit.collider.GetComponent<Turret>().Kill();

                    GameObject l_Player = l_RaycastPlayerHit.transform.gameObject;
                    if (l_Player.GetComponent<FPSController>() != null)
                        l_Player.GetComponent<FPSController>().OnLaser();
                    else if (l_Player.GetComponent<PortalButton>() != null)
                        l_Player.GetComponent<PortalButton>().Win();
                }
            }
        }

        if (m_DisableLaserOrNectFrame)
            m_Laser.gameObject.SetActive(false);

        m_DisableLaserOrNectFrame = true;
    }

    public void Refract()
    {
        if (!m_DisableLaserOrNectFrame)
            return;

        m_DisableLaserOrNectFrame = false;
        Vector3 l_Position = Vector3.forward * m_MaxDistance;
        Ray l_Ray = new Ray(m_Laser.transform.position, m_Laser.transform.forward);

        if (Physics.Raycast(l_Ray, out RaycastHit l_RaycastHit, m_MaxDistance, m_LaserLayerMask.value, QueryTriggerInteraction.Ignore))
        {
            l_Position = Vector3.forward * l_RaycastHit.distance;
            if (l_RaycastHit.collider.CompareTag("RefractionCube"))
                l_RaycastHit.collider.GetComponent<RefractionCube>().Refract();
        }

        m_Laser.SetPosition(1, l_Position);
        m_Laser.gameObject.SetActive(true);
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
    }

    void Kill()
    {
        this.gameObject.SetActive(false);
    }

    bool CanTeleport(Portal _Portal)
    {
        if (!_Portal.m_MirrorPortal.gameObject.activeSelf)
            return false;

        float l_MaxDotAngle = Mathf.Cos(m_MaxValidAngle * Mathf.Deg2Rad);
        Vector3 l_Direction = m_Rigidbody.linearVelocity.normalized;
        float l_DotAngle = Vector3.Dot(-l_Direction, _Portal.transform.forward);
        return l_DotAngle >= l_MaxDotAngle;
    }
    void Teleport(Portal _Portal)
    {
        Vector3 l_Direction = m_Rigidbody.linearVelocity.normalized;
        Vector3 l_WorldPosition = transform.position + l_Direction * m_TeleportPortalOffset;
        Vector3 l_WorldForward = transform.forward;
        Vector3 l_WorldLinearVelocity = m_Rigidbody.linearVelocity;
        Vector3 l_LocalPosition = _Portal.m_OtherPortalTransform.InverseTransformPoint(l_WorldPosition);
        Vector3 l_LocalForward = _Portal.m_OtherPortalTransform.InverseTransformDirection(l_WorldForward);
        Vector3 l_LocalLinearVelocity = _Portal.m_OtherPortalTransform.InverseTransformDirection(l_WorldLinearVelocity);

        float l_Scale = _Portal.m_MirrorPortal.transform.localScale.x / _Portal.transform.localScale.x; // considera lo de la escala
        m_Rigidbody.isKinematic = true; // considera lo de la escala
        m_Rigidbody.isKinematic = true;
        transform.position = _Portal.m_MirrorPortal.transform.TransformPoint(l_LocalPosition);
        transform.forward = _Portal.m_MirrorPortal.transform.TransformDirection(l_LocalForward);
        m_Rigidbody.isKinematic = false;
        m_Rigidbody.linearVelocity = _Portal.m_MirrorPortal.transform.TransformDirection(l_LocalLinearVelocity);
        transform.localScale = Vector3.one * transform.localScale.x * l_Scale; // considera lo de la escala
    }

    public void Restart()
    {
        this.gameObject.SetActive(true);
        m_Rigidbody.isKinematic = true;
        m_Rigidbody.isKinematic = false;
        transform.position = m_InitialPosition;
        transform.rotation = m_InitialRotation;
    }
}
