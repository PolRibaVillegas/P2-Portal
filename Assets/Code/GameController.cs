using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class GameController : MonoBehaviour
{
    public Transform m_DestroyObjects;
    static GameController m_GameController = null;
    public KeyCode m_RestarKeyCode = KeyCode.F5;
    FPSController m_Player;
    InGameUI m_IngameUI;
    List<DroneEnemy> m_Enemies = new List<DroneEnemy>();
    Fade m_Fade;

    private void Awake()
    {
        if (m_GameController == null)
        {
            m_GameController = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            GameObject.Destroy(gameObject);
    }

    private void Start()
    {
        
    }

    IEnumerator MakeThisLastStart()
    {
        yield return new WaitForEndOfFrame();

        m_Fade.gameObject.SetActive(true);
        StartCoroutine(m_Fade.FadeOut());
    }

    static public GameController GetGameController()
    {
        return m_GameController;
    }

    public void SetPlayer(FPSController Player)
    {
        m_Player = Player;
    }

    public FPSController GetPlayer()
    {
        return m_Player;
    }

    public void Restart()
    {
        for (int i = 0; i < m_DestroyObjects.childCount; i++)
            GameObject.Destroy(m_DestroyObjects.GetChild(i).gameObject);
        m_Player.Restart();
        StartCoroutine(m_Fade.FadeOut());
    }

    private void Update()
    {
        if (Input.GetKeyDown(m_RestarKeyCode))
            Restart();
    }

    public void SetIngameUI(InGameUI _IngameUI)
    {
        m_IngameUI = _IngameUI;
    }

    public InGameUI GetIngameUI()
    {
        return m_IngameUI;
    }

    public void AddEnemy(DroneEnemy Enemy)
    {
        m_Enemies.Add(Enemy);
    }

    public List<DroneEnemy> GetEnemies()
    {
        return m_Enemies;
    }

    public void SetFade(Fade _Fade)
    {
        this.m_Fade = _Fade;
        StartCoroutine(MakeThisLastStart());
    }

    public Fade GetFade()
    {
        return this.m_Fade;
    }
}
