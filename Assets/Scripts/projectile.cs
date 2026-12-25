using UnityEngine;

public class Projectile : MonoBehaviour
{
    public bool isHit = false, isRight = true;
    public float speed = 7f;

    void Start()
    {
        Destroy(gameObject, 5);
    }

    void Update()
    {
        if (isHit == false)
        {
            if (isRight == true)
                transform.Translate(Vector2.right * speed * Time.deltaTime);
            else
                transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") && isHit == false)
        {
            isHit = true;
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            Invoke(nameof(DestroyFireball), 1);
        }
        if (collision.gameObject.CompareTag("Hero") && isHit == false)
        {
            isHit = true;
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            collision.gameObject.GetComponent<HeroPlayer>().Hurt();
            Invoke(nameof(DestroyFireball), 1);
        }
    }

    void DestroyFireball()
    {
        Destroy(gameObject);
    }
}
