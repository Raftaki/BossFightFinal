using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class HeroPlayer : MonoBehaviour
{
    public Animator heroAnim;
    public int health = 100;
    public int meleeDamage = 25;
    public float runSpeed = 5f, jumpForce = 7f, attackCooldown = 0.5f;
    public bool onGround = true, blocking = false, isAlive = true, canAttack = true, inBossRange = false;
    public GameObject attackEffect;
    public TextMeshProUGUI healthText;
    public UIManager uimanager;
    public Boss boss;

    private void Start()
    {
        healthText.text = "Player Health: " + health.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (isAlive == true && uimanager.isGameOver == false)
        {
            //Attack
            if ((Keyboard.current.qKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame) && canAttack == true && blocking == false)
            {
                Attack();
            }
            //Jump
            if (Keyboard.current.wKey.wasPressedThisFrame && onGround == true)
            {
                Jump();
            }
            //Block
            if (Keyboard.current.fKey.isPressed)
            {
                Block();
            }
            else
            {
                heroAnim.SetBool("Block", false);
                blocking = false;
            }
            //Run
            if (blocking == false)
            {
                if (Keyboard.current.aKey.isPressed)
                {
                    RunLeft();
                }
                else if (Keyboard.current.dKey.isPressed)
                {
                    RunRight();
                }
                else
                {
                    heroAnim.SetBool("Run", false);
                }
            }
            else
            {
                heroAnim.SetBool("Run", false);
            }
        }
        else
        {
            heroAnim.SetBool("Run", false);
            heroAnim.SetBool("Block", false);
            blocking = false;
        }
    }

    #region Functions
    public void Attack()
    {
        canAttack = false;
        heroAnim.SetTrigger("Attack");

        Vector3 slashPos = transform.position + new Vector3(1, 0, 0);
        if (GetComponent<SpriteRenderer>().flipX == true)
        {
            slashPos = transform.position + new Vector3(-1, 0, 0);
        }
        GameObject effect = Instantiate(attackEffect, slashPos, Quaternion.identity);
        Destroy(effect, 1);

        if (inBossRange == true)
        {
            boss.Hurt(meleeDamage);
        }

        Invoke(nameof(ResetAttack), attackCooldown);
    }
    void ResetAttack()
    {
        canAttack = true;
    }
    public void Block()
    {
        heroAnim.SetBool("Block", true);
        blocking = true;
    }
    public void Jump()
    {
        heroAnim.SetTrigger("Jump");
        onGround = false;
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    public void RunRight()
    {
        heroAnim.SetBool("Run", true);
        GetComponent<SpriteRenderer>().flipX = false;
        transform.Translate(Vector2.right * runSpeed * Time.deltaTime);
    }
    public void RunLeft()
    {
        heroAnim.SetBool("Run", true);
        GetComponent<SpriteRenderer>().flipX = true;
        transform.Translate(Vector2.left * runSpeed * Time.deltaTime);
    }
    public void Hurt()
    {
        if (isAlive == true)
        {
            if (blocking == false)
            {
                health = Mathf.Clamp(health - 25, 0, 100);
                healthText.text = "Player Health: " + health.ToString();
                if (health <= 0)
                {
                    Death();
                }
                else
                {
                    heroAnim.SetTrigger("Hurt");
                }
            }
            else if (blocking == true)
            {
                health = Mathf.Clamp(health - 10, 0, 100);
                healthText.text = "Player Health: " + health.ToString();
                if (health <= 0)
                {
                    Death();
                }
                else
                {
                    heroAnim.SetTrigger("BlockHit");
                }
            }
        }
    }
    public void Death()
    {
        isAlive = false;
        heroAnim.SetBool("Death", true);
        uimanager.ShowEndGame(false);
    }
    #endregion

    #region Collision Detections
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            if (isAlive == false)
            {
                GetComponent<Rigidbody2D>().simulated = false;
            }
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            inBossRange = true;
            boss = collision.gameObject.GetComponent<Boss>();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            inBossRange = false;
        }
    }
    #endregion
}
