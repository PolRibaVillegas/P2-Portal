using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Events;

public class PortalButton : MonoBehaviour
{
    public List<string> m_InteractorTag; 
    public UnityEvent m_Event;
    public UnityEvent m_OffEvent;

    public FPSController m_Player;

    private void OnTriggerEnter(Collider other)
    {
        for (int i = 0; i < m_InteractorTag.Count; i++)
        {
            if (other.CompareTag(m_InteractorTag[i]))
            {
                m_Event.Invoke();
                break;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        for (int i = 0; i < m_InteractorTag.Count; i++)
        {
            if (other.CompareTag(m_InteractorTag[i]))
            {
                m_OffEvent.Invoke();
                break;
            }
        }
    }

    public void Win()
    {
        if (m_Player != null)
            m_Player.Win();
    }
}
