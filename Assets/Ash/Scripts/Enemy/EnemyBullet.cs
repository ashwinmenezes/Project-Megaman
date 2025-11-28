using Sebastian;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Brackeys
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyBullet : MonoBehaviour
    {
        public float Damage;
        public float speed = 20f;
        Rigidbody2D rb;
        public GameObject trail;
        public GameObject sourceParticle;
        public ParticleSystem impactParticles;

        // Start is called before the first frame update
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = transform.right * speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>())     // if enemybullet and hits player, damage and destroy
            {
                other.GetComponent<Health>().Damage(Damage);
            }
            else if (other.GetComponent<EnemyController>() || other.GetComponent<PlayerBullet>() || other.GetComponent<EnemyBullet>())     // if enemybullet and hits enemy, do nothing
            {
                return;
            }

            StartCoroutine(ImpactThenDestroy());
        }

        void OnBecameInvisible()
        {
            Destroy(gameObject);
        }

        IEnumerator ImpactThenDestroy()
        {
            rb.linearVelocity = Vector2.zero;
            sourceParticle.SetActive(false);
            trail.SetActive(false);
            impactParticles.Play();

            yield return new WaitForSeconds(impactParticles.startLifetime);

            Destroy(gameObject);
            yield return null;
        }
    }
}
