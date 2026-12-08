using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SantaManager : MonoBehaviour
{

    [Header("Sprite Settings")]
    public SpriteRenderer SantaFace;
    public Animator Animator;
    public Sprite NormalNeutral;
    public Sprite NormalAttacking;
    public Sprite RageNeutral;
    public Sprite RageAttacking;
    [Header("Santa Speed Settings")]
    [SerializeField] private Rigidbody2D SantaRigidbody;
    [SerializeField] private float SantaSpeed = 0f;
    [SerializeField] private bool Active = false; 

    [Header("Santa Attack Settings")]
    [SerializeField] private int SantaDamage = 1;
    [SerializeField] private float SantaAttackDelay = 1f;
    //[SerializeField] private bool Attacking = false;
    public List<GameObject> targets = new List<GameObject>();

    [Header("Santa Frost Settings")]
    public float SantaFrost = 0f;
    [SerializeField] public float SantaFrostLimit;
    public bool enraged;

    [Header("Santa Timer Settings")]
    [SerializeField] private float timeSinceAttack;

    public GameObject AudioManager;


    void Start()
    {
        SantaRigidbody = GetComponent<Rigidbody2D>();
        StartSanta();
    }


    void Update()
    {
        if (!Active) return;
        
        if (targets.Count > 0)
        {
            Attack();
        }
        Enrage();
        IncreaseStats();
        ManageFace();
        if (SantaFrost >= SantaFrostLimit)
        {
            Debug.Log("Snowgrave1");
            Snowgrave();
            StartCoroutine(DieAfterTime(10f));
        }


    }

    private void FixedUpdate()
    {
        
        if (targets.Count <= 0 && Active)
        {
            Move();
        }
        else
        {
            SantaRigidbody.linearVelocity = Vector2.zero;
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider.gameObject != gameObject)
            return;

            targets.Add(collision.gameObject);
            collision.gameObject.GetComponent<ObjectStats>().Colliding = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (targets.Count > 1)
        {
            targets[targets.IndexOf(collision.gameObject)] = targets[targets.Count - 1];
            targets.RemoveAt(targets.Count - 1);
            targets.TrimExcess();
        }
        else { targets.Remove(collision.gameObject); }

        collision.gameObject.GetComponent<ObjectStats>().Colliding = false;
    }

    private void Move()
    {
        SantaRigidbody.linearVelocity = Vector2.down * SantaSpeed;
    }

    private void Attack() 
    {
        if(CDTimer(ref SantaAttackDelay, ref timeSinceAttack)) 
        {
            
            try
            {
                GameObject target = targets[UnityEngine.Random.Range(0, targets.Count)];
                target.GetComponent<ObjectStats>().TakeDamage(SantaDamage);
                if (target.GetComponent<ObjectStats>().Health <= 0)
                {
                    if (targets.Count > 1)
                    {
                        targets[targets.IndexOf(target)] = targets[targets.Count - 1];
                        targets.RemoveAt(targets.Count - 1);
                        targets.TrimExcess();
                    }
                    else {targets.Remove(target); }
                    Destroy(target);
                }
                timeSinceAttack = 0f;

            }
            catch (Exception e)
            {
                Debug.LogError("Error occurred while attacking target: " + e.Message);
            }
        }
  
    }
    public void StartFrost()
    {
        StartCoroutine(Frost());
    }
    IEnumerator Frost()
    {
        while (true)
        {
            SantaFrost += Time.deltaTime;
            yield return null;
        }
    }
    public void Enrage()
    {
        if (SantaFrost <= (SantaFrostLimit * 0.666f)) return;
        enraged = true;
        Animator.SetBool("enraged", true);
    }
    private void IncreaseStats()
    {
        if (SantaFrost >= (SantaFrostLimit * 0.666f))
        {
            SantaSpeed = 2;
            SantaDamage = 2;
        }
        else if (SantaFrost >= (SantaFrostLimit * 0.47f))
        {
            SantaSpeed = 1.75f;
            SantaDamage = 1;
        }
        else if (SantaFrost >= (SantaFrostLimit * 0.33f))
        {
            SantaSpeed = 1.5f;
            SantaDamage = 1;
        }
        else if (SantaFrost >= (SantaFrostLimit * 0.2f))
        {
            SantaSpeed = 1.25f;
            SantaDamage = 1;
        }
        else
        {
            SantaSpeed = 1;
            SantaDamage = 1;
        }

    }
    public void Snowgrave()
    {
        Debug.Log("Snowgrave");
        Active = false;
        Animator.SetBool("enraged", false);
        Animator.SetBool("dead", true);
        SantaFace.sprite = null;
        AudioManager.SetActive(false);
        StartCoroutine(nameof(SendToWin), 10);
        
    }
    IEnumerator DieAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene("Win");
    }       
    private void ManageFace()
    {
        if(targets.Count > 0)
        {
            if (enraged)
            {
                SantaFace.sprite = RageAttacking;
            }
            else
            {
                SantaFace.sprite = NormalAttacking;
            }
        }
        else
        {
            if (enraged)
            {
                SantaFace.sprite = RageNeutral;
            }
            else
            {
                SantaFace.sprite = NormalNeutral;
            }
            if (Animator.GetBool("dead"))
            {
                SantaFace.enabled = false;
            }
           
        }
    }
    public void StartSanta()
    {
        Active = true;
    }


    private bool CDTimer(ref float cooldown, ref float timeElapsed) 
    {
        timeElapsed += Time.deltaTime;
        if(timeElapsed >= cooldown) 
        {
            return true;
        }
        else { return false; }
    }

    IEnumerator SendToWin(float time) 
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene("Win");


    }
}
