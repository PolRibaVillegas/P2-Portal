using System.Collections.Generic;
using UnityEngine;

public class PortalPreview : MonoBehaviour
{
    public FPSController m_Player;
    public List<Transform> m_ValidPositions;
    public float m_RaycastValidationOffsetDistance = 0.1f;
    public float m_MaxAngleValidation = 5.0f;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public bool IsValidPosition(Vector3 Position, Vector3 Normal)
    {
        Camera l_Camera = m_Player.m_Camera;
        transform.position = Position;
        transform.rotation = Quaternion.LookRotation(Normal);
        float l_MaxValidDotAngle = Mathf.Cos(m_MaxAngleValidation + Mathf.Deg2Rad);

        for (int i = 0; i < m_ValidPositions.Count; i++)
        {
            Vector3 l_Direction = m_ValidPositions[i].position - l_Camera.transform.position;
            float l_Distance = l_Direction.magnitude + m_RaycastValidationOffsetDistance;
            l_Direction = l_Direction.normalized;
            Ray l_Ray = new Ray(l_Camera.transform.position, l_Direction);
            if (Physics.Raycast(l_Ray, out RaycastHit l_HitInfo, l_Distance, m_Player.m_ShootLayerMask.value, QueryTriggerInteraction.Ignore))
            {
                if (l_HitInfo.collider.CompareTag("PortalEnabled"))
                {
                    float l_DistanceToHitPoint = Vector3.Distance(l_HitInfo.point, m_ValidPositions[i].position);
                    if (l_DistanceToHitPoint < m_RaycastValidationOffsetDistance)
                    {
                        float l_DotAngle = Vector3.Dot(Normal, l_HitInfo.normal);
                        if (l_DotAngle < l_MaxValidDotAngle)
                            return false;
                    }
                    else return false;
                }
                else
                    return false;
            }
            else
                return false;
        }
        return true;
           
    }
}
