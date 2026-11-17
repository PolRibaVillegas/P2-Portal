using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class GameController : MonoBehaviour
{
    static GameController m_GameController = null;
    private FPSController m_Player;
    private List<Turret> m_Turrets = new List<Turret>();
    private List<CompanionCube> m_CompanionCubes = new List<CompanionCube>();
    private List<RefractionCube> m_RefractionCubes = new List<RefractionCube>();

    //InGameUI m_IngameUI;
    //Fade m_Fade;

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

    IEnumerator MakeThisLastStart()
    {
        yield return new WaitForEndOfFrame();

        //m_Fade.gameObject.SetActive(true);
        //StartCoroutine(m_Fade.FadeOut());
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

    public void AddTurret(Turret _Turret)
    {
        m_Turrets.Add(_Turret);
    }

    public void AddCompanionCube(CompanionCube _CompanionCube)
    {
        m_CompanionCubes.Add(_CompanionCube);
    }

    public void AddRefractionCube(RefractionCube _RefractionCube)
    {
        m_RefractionCubes.Add(_RefractionCube);
    }

    public void Restart()
    {
        m_Player.Restart();
        for (int i = 0; i < m_Turrets.Count; i++)
            m_Turrets[i].Restart();
        for (int i = 0; i < m_CompanionCubes.Count; i++)
            m_CompanionCubes[i].Restart();
        for (int i = 0; i < m_RefractionCubes.Count; i++)
            m_RefractionCubes[i].Restart();

        //StartCoroutine(m_Fade.FadeOut());
    }

    /*
    public void SetIngameUI(InGameUI _IngameUI)
    {
        m_IngameUI = _IngameUI;
    }

    public InGameUI GetIngameUI()
    {
        return m_IngameUI;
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
    */
}
