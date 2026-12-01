using System;
using UnityEngine;

public class Npc_Actor : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        if (_animator == null) return;
        
        _animator.SetTrigger("getHit");
    }
}
