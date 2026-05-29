using UnityEngine;

namespace LowPolyGame.Gameplay.Character
{
    public sealed class PlayerStats : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField, Min(0)] private int currentHealth = 100;
        [SerializeField, Min(0)] private int coins;
        [SerializeField, Min(0)] private int experience;

        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;
        public int Coins => coins;
        public int Experience => experience;

        public void AddHealth(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            coins += amount;
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            experience += amount;
        }
    }
}
