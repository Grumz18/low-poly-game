using LowPolyGame.Gameplay.Character;
using UnityEngine;

namespace LowPolyGame.Gameplay.Interaction
{
    public enum CollectibleType
    {
        Coin,
        Health,
        XP
    }

    [DisallowMultipleComponent]
    public sealed class Collectible : MonoBehaviour, IInteractable
    {
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private CollectibleType type = CollectibleType.Coin;
        [SerializeField] private bool destroyOnCollect = true;

        public int Amount => amount;
        public CollectibleType Type => type;

        public void Interact(GameObject actor)
        {
            if (actor == null)
            {
                return;
            }

            PlayerStats playerStats = actor.GetComponentInParent<PlayerStats>();
            if (playerStats == null)
            {
                Debug.LogWarning("Collectible interaction requires PlayerStats on the actor.", this);
                return;
            }

            ApplyCollectible(playerStats);

            if (destroyOnCollect)
            {
                Destroy(gameObject);
                return;
            }

            gameObject.SetActive(false);
        }

        private void ApplyCollectible(PlayerStats playerStats)
        {
            switch (type)
            {
                case CollectibleType.Coin:
                    playerStats.AddCoins(amount);
                    break;
                case CollectibleType.Health:
                    playerStats.AddHealth(amount);
                    break;
                case CollectibleType.XP:
                    playerStats.AddExperience(amount);
                    break;
            }
        }
    }
}
