using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>ゴーストアクション</summary>
public class Ghost_trigger : MonoBehaviour,ObjectHitAction
{
    [SerializeField] private Ghost ghost;

    public void HitAction()
    {
        ghost.HitAction();
    }

    public void DamageAction()
    {
        ghost.DamageAction();
    }

    public void ExitAction()
    {
        ghost.ExitAction();
    }
}
