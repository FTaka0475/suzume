using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Instantiate_seed : MonoBehaviour
{

    [SerializeField, Header("Position")] private Transform[] seed_position;
    [SerializeField, Header("Seed")] private GameObject Prefab_seed;
    [SerializeField, Header("種の生成数")] private int seed_num;
    private List<int> usedPositions = new List<int>();
    private float mynumber;
    // Start is called before the first frame update
    private void Start()
    {
        for(int i = 0; i < seed_num; i++)
        {
            //int randomIndex = Random.Range(0, seed_position.Length);
            int randomIndex = GetrandomIndex();
            Debug.Log($"randomIndex{randomIndex}");
            if (randomIndex == -1) return;

            GameObject seedobj = Instantiate(Prefab_seed, seed_position[randomIndex].position, Quaternion.identity);

            seedobj.GetComponent<seed>().instantiate_seed = this;
            usedPositions.Add(randomIndex);
            //Debug.Log($"{i + 1}回Instantiateされた");
        }
        Debug.Log($"<color=red>種追加終了</color>");
    }
    
    /// <summary>
    /// seedを移動させる関数
    /// </summary>
    /// <param name="seed"></param>
    public void MovePosition(GameObject seed)
    {
        if (seed_position.Length == 0) return;
        // 長さを確認
        //Debug.Log($"seed_position.Length: {seed_position.Length}"); 
        //種のポジションから使っている添え字を取得
        int oldindex = -1;
        //被りがないようにする
        for(int i = 0; i　< seed_position.Length;i++)
        {
            if(Vector3.Distance(seed_position[i].position, seed.transform.position) < 0.1f)
            {
                oldindex = i;
                float testtest = Vector3.Distance(seed_position[i].position, seed.transform.position);
                Debug.Log($"testtest:{testtest}");
                break;
            }
        }
        //配列からランダムな位置を取得
        int randomIndex = GetrandomIndex();
        seed.transform.position = seed_position[randomIndex].position;
        
        if (oldindex != -1)
        {
            //使っていたポジションを空ける
            usedPositions.Remove(oldindex);
            Debug.Log("<color=blue>消す</color>");
        }
        else
        {
            Debug.Log("<color=blue>エラー</color>");
        }
        usedPositions.Add(randomIndex);
    }

    private int GetrandomIndex()
    {
        List<int> Inposition = new List<int>();
        Debug.Log($"seed_position.Length:{seed_position.Length}");
        //使用されているない位置をリストに追加
        for(int i = 0; i < seed_position.Length;i++)
        {
            //ここで未使用の数値が分かる
            if (!usedPositions.Contains(i))
            {
                Inposition.Add(i);
            }
            
        }
        // 長さを確認
        //Debug.Log($"seed_position.Length: {seed_position.Length}");
        // usedPositionsのカウントを確認
        //Debug.Log($"usedPositions.Count: {usedPositions.Count + 1}"); 

        if (Inposition.Count == 0)
        {
            Debug.Log("生成できる位置がない");
            return -1;
        }
        //使われていない添え字をランダムで取得
        int randomIndex = Random.Range(0, Inposition.Count);
        return Inposition[randomIndex] ;
    }

}
