using UnityEngine;
using FMODUnity;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 25f;
    [SerializeField] private float timeDestroy = 0.5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private GameObject bloodPrefabs;

    [Header("FMOD Audio")]
    [SerializeField] private EventReference gunShotEvent;

    public void PlayGunShot()
    {
        if (!gunShotEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(gunShotEvent, transform.position);
        }
    }

    void Start()
    {
        PlayGunShot();
        Destroy(gameObject, timeDestroy);
    }

    void Update()
    {
        MoveBullet();
    }

    void MoveBullet()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                if (bloodPrefabs != null)
                {
                    GameObject blood = Instantiate(bloodPrefabs, transform.position, Quaternion.identity);
                    Destroy(blood, 1f);
                }
            }
            Destroy(gameObject);
        }
    }
}