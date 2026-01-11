using UnityEngine;

namespace Player
{
    public class Checkpoint : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
                if (respawn != null)
                {
                    respawn.SetRespawnPoint(transform.position);
                }
            }
        }
    }
}