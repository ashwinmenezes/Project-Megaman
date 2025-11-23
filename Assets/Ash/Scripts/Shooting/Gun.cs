using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Brackeys
{
    public class Gun : MonoBehaviour
    {
        public bool isPlayerGun = false;
        public GameObject bulletPrefab;
        public LineRenderer line;
        public bool isLemon = true;

        public PlayerGun_Animation pgAnim;

        public IEnumerator ShootLine()
        {
            RaycastHit2D hitInfo = Physics2D.Raycast(transform.position, transform.right);

            if (hitInfo)
            {
                // <Damage Enemy here>
                if (hitInfo.collider.gameObject.GetComponent<Health>())
                {
                    hitInfo.collider.gameObject.GetComponent<Health>().Damage(30f);
                }

                // <Spawn Impact Effect here>

                //pgAnim.PlayShootingAnimation(hitInfo.point);
                //line.SetPosition(0, transform.position);
                //line.SetPosition(1, hitInfo.point);
            }
            else
            {
                pgAnim.PlayShootingAnimation();
                //line.SetPosition(0, transform.position);
                //line.SetPosition(1, transform.position + transform.right * 100);
            }

            //line.enabled = true;
            //yield return new WaitForSeconds(0.02f);
            //line.enabled = false;

            yield return null;
        }

        public void ShootLemon(float damage)
        {
            GameObject g = Instantiate(bulletPrefab, transform.position, transform.rotation);

            if (g.GetComponent<EnemyBullet>())
            {
                g.GetComponent<EnemyBullet>().Damage = damage;
            }
            else if (g.GetComponent<PlayerBullet>())
            {
                g.GetComponent<PlayerBullet>().Damage = damage;
            }

            //if (isPlayerGun)
            //{
            //    pgAnim.PlayShootingAnimation();
            //}
        }
    }
}
