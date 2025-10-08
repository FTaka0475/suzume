using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using DG.Tweening;

public class Ghost : MonoBehaviour
{
    [Header("初期位置"), SerializeField] private GameObject Startobject;
    [Header("移動の折り返し地点"), SerializeField] private GameObject ReturnObject;
    [Header("振り向きのディレイ時間"), SerializeField] private float Deleytime;
    [Header("振り向き時間"), SerializeField] private float Terntime;
    private int count = 1;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform goal;
    [SerializeField] private Transform start_pos;
    private bool target = false;
    private bool turnflug = false;

    // Start is called before the first frame update
    void Start()
    {
        Move();
        Debug.Log(gameObject.transform.localScale);
        gameObject.transform.localScale = new Vector3(1, 1, 1);
        agent.angularSpeed = 540;
        
    }

    // Update is called once per frame
    void Update()
    {
        if(target)
        {
            agent.destination = goal.position;
            Debug.Log($"goal.position:{goal.position}");
        }
        
    }

    public void DamageAction()
    {
        Debug.Log("プレイヤーがやられた！");
        var gamemanager = GameManager.Instance;
        GameManager.score -= 5;
        ExitAction();
    }
    public void HitAction()
    {
        target = true;
        
    }

    public void ExitAction()
    {
        Debug.Log(new Vector3(start_pos.transform.position.x, start_pos.transform.position.y, start_pos.transform.position.z));
        //初めの状態に戻る
        Reset();
        Vector3 resetrotation = Startobject.transform.eulerAngles;
        this.transform.DOMove(new Vector3(start_pos.transform.position.x, start_pos.transform.position.y, start_pos.transform.position.z),1f).SetEase(Ease.Linear).OnComplete(() => {
            //Debug.Log($"{new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z)} - {-new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z)} = {new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z) - new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z)}");
            this.transform.DORotate(-new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z) - new Vector3(start_pos.transform.rotation.x, start_pos.transform.rotation.y, start_pos.transform.rotation.z) + resetrotation, Terntime / 2)
            .SetDelay(Deleytime).OnComplete(() => { agent.ResetPath();; Move(); });
             });
        //agent.destination = start_pos.position;
    }
    private void Move()
    {
        var sequence = DOTween.Sequence();
        //折り返し地点の場合に元の位置に戻るようにする
        Vector3 destpoint = turnflug? Startobject.transform.position:ReturnObject.transform.position;

        sequence.Append(gameObject.transform.DOMove(destpoint, 3f).SetEase(Ease.Linear).OnComplete(() =>
        {
            //Debug.Log("ループ");
            
            gameObject.transform.DOLocalRotate(new Vector3(0, 180f * (count % 2), 0), Terntime, RotateMode.FastBeyond360).SetDelay(Deleytime);
            count++;
            turnflug = !turnflug;
        }));
        sequence.AppendInterval(Deleytime);
        sequence.Play().OnUpdate(() => { if (target) { sequence.Kill(); } }).OnComplete(() => { Move(); });
    }

    /// <summary>
    /// Ghostの状態をリセットする関数
    /// </summary>
    private void Reset()
    {
        agent.destination = start_pos.position;
        count = 1;
        target = false;
        turnflug = false;
    }
}
