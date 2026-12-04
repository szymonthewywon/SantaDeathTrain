using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SantaManager : MonoBehaviour
{
    [Header("Santa Speed Settings")]
    [SerializeField] private Rigidbody2D SantaRigidbody;
    [SerializeField] private float SantaSpeed = 0f;
    [SerializeField]private bool Active = false; 

    [Header("Santa Attack Settings")]
    [SerializeField] private int SantaDamage = 1;
    [SerializeField] private float SantaAttackDelay = 1f;
    [SerializeField] private bool Attacking = false;
    public List<GameObject> targets = new List<GameObject>();

    [Header("Santa Frost Settings")]
    public float SantaFrost = 0f;
    [SerializeField] private float SantaFrostLimit;
    

    void Start()
    {
        SantaRigidbody = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        if (!Active) return;
        if (Attacking) return;
        if (targets.Count > 0)
        {
            StartCoroutine(Attack());
        }
        else
        {
            Move();
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        targets.Add(collision.gameObject);
    }

    private void Move()
    {
        SantaRigidbody.linearVelocity = Vector2.right * SantaSpeed;
    }

    IEnumerator Attack() 
    { 
        while (true) {
            Attacking = true;
            GameObject target = targets[UnityEngine.Random.Range(0, targets.Count)];
            try
            {
                target.GetComponent<ObjectHealth>().TakeDamage(SantaDamage);
                if (target.GetComponent<ObjectHealth>().Health <= 0)
                {
                    targets.Remove(target);
                    Destroy(target);
                }

            }
            catch (Exception e)
            {
                Debug.LogError("Error occurred while attacking target: " + e.Message);
            }
            if (targets.Count == 0)
            {
                Attacking = false;
                yield break;
            }
            yield return new WaitForSeconds(SantaAttackDelay);
        }
    }
    IEnumerator Frost()
    {
        while (true)
        {
            SantaFrost += Time.deltaTime;
            if (SantaFrost >= SantaFrostLimit)
            {
                Active = false;
                yield break;
            }
            yield return null;
        }
    }


    public void StartSanta()
    {
        Active = true;
        StartCoroutine(Frost());
    }
}
