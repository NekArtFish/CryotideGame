using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 45f;
    public int damage = 35;
    public bool isCrit = false;
    public ElementType element = ElementType.None;

    void Start()
    {
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            BugEnemy enemy = (BugEnemy)other.GetComponent(typeof(BugEnemy));
            if (enemy != null)
            {
                enemy.TakeHit(damage, isCrit, element);
            }
            Destroy(gameObject);
        }
    }
}
