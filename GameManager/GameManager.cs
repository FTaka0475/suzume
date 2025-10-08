using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    /// <summary>
    /// スコア
    /// </summary>
    public static int score = 0;

    ///// <summary>
    ///// コンボ
    ///// </summary>
    //public static int combo = 0;


    [SerializeField, Header("AudioSource")] public AudioSource audiosource_BGM;
    [SerializeField] public AudioSource audiosource_SE;
    /// <summary>BGMオーディオソース</summary>
    [SerializeField, Header("BGM")] private AudioClip audioclip_bgm;
    /// <summary>SEオーディオソース</summary>
    [SerializeField, Header("SE")] private AudioClip Findseed;
    [SerializeField] private AudioClip SelectHandmove;
    [SerializeField] private AudioClip SelectHand;
    [SerializeField] private AudioClip StartCountDown;
    [SerializeField] private AudioClip PauseSE;
    [SerializeField] private AudioClip JumpSE;
    [SerializeField] private AudioClip Endgame;
    [SerializeField] private AudioClip DamageSE;


    // Start is called before the first frame update
    private void Awake()
    {
        score = 0;
       if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 120;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        audiosource_BGM.loop = true;
        SetBGM();
    }
    /// <summary>
    /// GameManager:BGM
    /// </summary>
    public void SetBGM()
    {
        audiosource_BGM.clip = audioclip_bgm;
        audiosource_BGM.Play();
    }
    /// <summary>
    /// GameManager:seedを拾ったときSE
    /// </summary>
    public void Find()
    {
        audiosource_SE.PlayOneShot(Findseed);
    }
    /// <summary>
    /// GameManager:ハンドを動かしたときSE
    /// </summary>
    public void Selecthand()
    {
        audiosource_SE.PlayOneShot(SelectHandmove);
    }
    /// <summary>
    /// GameManager:ボタンを押したときSE
    /// </summary>
    public void Selectedhand()
    {
        audiosource_SE.PlayOneShot(SelectHand);
    }
    /// <summary>
    /// GameManager:スタートカウントダウンSE
    /// </summary>
    public void Startcountdown()
    {
        audiosource_SE.PlayOneShot(StartCountDown);
    }
    /// <summary>
    /// GameManager:ポーズ時のSE
    /// </summary>
    public void Pausese()
    {
        audiosource_SE.PlayOneShot(PauseSE);
    }
    /// <summary>
    /// GameManager:ジャンプSE
    /// </summary>
    public void Jumpse()
    {
        audiosource_SE.PlayOneShot(JumpSE);
    }
    /// <summary>
    /// GameManager:タイムアップSE
    /// </summary>
    public void EndGame()
    {
        audiosource_SE.PlayOneShot(Endgame);
    }
    /// <summary>
    /// GameManager:ダメージSE
    /// </summary>
    public void Damagese()
    {
        audiosource_SE.PlayOneShot(DamageSE);
    }
}

