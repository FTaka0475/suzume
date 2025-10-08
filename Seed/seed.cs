using DG.Tweening.Core.Easing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class seed : MonoBehaviour, ObjectHitAction
{

    [SerializeField] public Instantiate_seed instantiate_seed;
    [SerializeField, Header("ƒXƒRƒA”")] private int numscore = 10;
    
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //í‚É“–‚½‚Á‚½‚Ìˆ—
    public void HitAction()
    {
        Debug.Log($"seed‚ÌHitAction‚ªˆ—‚³‚ê‚½");
        GameManager.score += numscore;
        //Œø‰Ê‰¹
        GameManager.Instance.Find();
        instantiate_seed.MovePosition(gameObject);
    }

    public void SeedDestroy()
    {
        Destroy(gameObject);
    }
}
