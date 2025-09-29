using UnityEngine;

namespace CarXTest
{
    public abstract class BaseProjectile : MonoBehaviour
    {
        protected int m_damage;
        protected float m_speed;

        public virtual void Initialize(ProjectileConfigSO config)
        {
            m_damage = config.Damage;
            m_speed = config.Speed;
        }
        
        protected virtual void OnTriggerEnter(Collider other)
        {
            OnHit(other.GetComponent<IHittable>());
        }
        
        protected virtual void OnHit(IHittable target)
        {
            if (target == null)
                return;

            target.Hit(m_damage);
            Destroy(gameObject);
        }
    }
}