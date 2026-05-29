using UnityEngine;

namespace LowPolyGame.Core.Level
{
    public sealed class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private Transform spawnPoint;

        private void Awake()
        {
            SpawnOrMovePlayer();
        }

        private void SpawnOrMovePlayer()
        {
            Transform targetSpawnPoint = spawnPoint != null ? spawnPoint : transform;
            GameObject player = GameObject.FindWithTag("Player");

            if (player == null)
            {
                if (playerPrefab == null)
                {
                    Debug.LogError("PlayerSpawner requires a player prefab when no Player exists in the scene.", this);
                    return;
                }

                player = Instantiate(playerPrefab);
            }

            player.transform.SetPositionAndRotation(targetSpawnPoint.position, targetSpawnPoint.rotation);
        }
    }
}
