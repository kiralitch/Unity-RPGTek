using System;
using UnityEngine;

public class Npc_Actor : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public bool GetHit()
    {
        if (_animator == null) return false;
        
        _animator.SetTrigger("getHit");
        return true;
    }
    
}
