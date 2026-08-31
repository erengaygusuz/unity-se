using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObjectPoolPattern
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class ProjectileRecycleZone2D : MonoBehaviour
    {
        private void Reset()
        {
            BoxCollider2D collider =
                GetComponent<BoxCollider2D>();

            collider.isTrigger = true;
        }
    }
}
