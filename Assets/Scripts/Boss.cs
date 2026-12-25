using System.Collections;
using TMPro;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public Animator bossAnim;
    public int health = 150, phase2Health = 150;
    public bool isAlive = true, isPhase2 = false;
    public float randomSecond;
    public GameObject fireball;
    public Transform firePoint;
    public GameObject attackEffect, hurtEffect, phase2Effect;
    public HeroPlayer heroPlayer;
    public TextMeshProUGUI bossHealthText;
    public UIManager uimanager;

    void Start()
    {
        bossHealthText.text = "Boss Health: " + health.ToString();
        StartCoroutine(ThrowFireball());
    }

    IEnumerator ThrowFireball()
    {
        if (isPhase2 == false)
        {
            randomSecond = Random.Range(2f, 3f);
        }
        else
        {
            randomSecond = Random.Range(1f, 2f);
        }

        yield return new WaitForSeconds(randomSecond);

        if (isAlive == true && heroPlayer.isAlive == true)
        {
            bossAnim.SetTrigger("Attack");
            yield return new WaitForSeconds(0.5f);

            if (isAlive == true && heroPlayer.isAlive == true)
            {
                SpawnFireball();
            }

            //Phase 2 double attack
            if (isPhase2 == true && isAlive == true && heroPlayer.isAlive == true)
            {
                yield return new WaitForSeconds(0.5f);
                if (isAlive == true && heroPlayer.isAlive == true)
                {
                    SpawnFireball();
                }
            }

            StartCoroutine(ThrowFireball());
        }
    }

    void SpawnFireball()
    {
        GameObject effect = Instantiate(attackEffect, firePoint.position, Quaternion.identity);
        Destroy(effect, 2);

        GameObject newFireball = Instantiate(fireball, firePoint.position, Quaternion.identity);
        newFireball.GetComponent<Projectile>().isRight = false;
        if (isPhase2 == true)
        {
            newFireball.GetComponent<Projectile>().speed = 10f;
        }
        else
        {
            newFireball.GetComponent<Projectile>().speed = 7f;
        }
    }

    public void Hurt(int damage)
    {
        if (isAlive == true)
        {
            health = Mathf.Clamp(health - damage, 0, 150);

            GameObject effect = Instantiate(hurtEffect, firePoint.position, Quaternion.identity);
            Destroy(effect, 2);

            if (isPhase2 == false)
            {
                bossHealthText.text = "Boss Health: " + health.ToString();
            }
            else
            {
                bossHealthText.text = "Boss (Phase 2): " + health.ToString();
            }

            if (health <= 0)
            {
                if (isPhase2 == false)
                {
                    StartPhase2();
                }
                else
                {
                    Death();
                }
            }
            else
            {
                bossAnim.SetTrigger("Hurt");
            }
        }
    }

    public void StartPhase2()
    {
        isPhase2 = true;
        health = phase2Health;
        bossHealthText.text = "Boss (Phase 2): " + health.ToString();
        GetComponent<SpriteRenderer>().color = Color.red;

        GameObject effect = Instantiate(phase2Effect, firePoint.position, Quaternion.identity);
        Destroy(effect, 2);
        bossAnim.SetTrigger("Attack");
    }

    public void Death()
    {
        isAlive = false;
        bossAnim.SetBool("Death", true);
        GetComponent<BoxCollider2D>().enabled = false;
        uimanager.ShowEndGame(true);
    }
}
