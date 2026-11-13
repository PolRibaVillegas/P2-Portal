using UnityEngine;

public class RefractionCube : MonoBehaviour
{
    public LineRenderer m_Laser;
    bool m_DisableLaserOrNectFrame = true;
    public float m_MaxDistance = 50;
    public LayerMask m_LaserLayerMask;
    public LayerMask m_PlayerLayerMask;
    private void Update()
    {
        if (m_Laser.gameObject.active)
        {
            Debug.Log("Pucheroto Activo");
            Vector3 l_Position = Vector3.forward * m_MaxDistance;

            Ray l_Ray = new Ray(m_Laser.transform.position, m_Laser.transform.forward);

            if (m_Laser.enabled)
            {
                if (Physics.Raycast(l_Ray, out RaycastHit l_RaycastPlayerHit, m_MaxDistance, m_PlayerLayerMask.value, QueryTriggerInteraction.Ignore))
                {
                    GameObject l_Player = l_RaycastPlayerHit.transform.gameObject;
                    if (l_Player.GetComponent<FPSController>() != null)
                        l_Player.GetComponent<FPSController>().OnLaser();
                }
            }
        }
        else
        {
            Debug.Log("Pucheroto Inactivo");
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
}
