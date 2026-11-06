using UnityEngine;

public class CompanionSpawner : MonoBehaviour
{
    public Transform m_SpawnPosition;
    public GameObject m_CompaionCube;

    public void Execute()
    {
        GameObject l_GameObject = GameObject.Instantiate(m_CompaionCube);
        l_GameObject.transform.position = m_SpawnPosition.position;
    }
}
