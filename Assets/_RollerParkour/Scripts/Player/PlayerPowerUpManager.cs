using System;
using Interfaces;
using PowerUp;
using UnityEngine;

namespace Player
{
    public class PlayerPowerUpManager : MonoBehaviour, IShieldable
    {
        bool hasShield;
        public ActiveTimedPowerUp ActiveTimedPowerUp { get; private set;}
        
        public void ApplyPowerUp(PowerUpEffect powerUpEffect)
        {
            if (powerUpEffect is TimedPowerUpEffect timedPowerUpEffect)
            {
                ApplyTimedPowerUp(timedPowerUpEffect);
            }
            powerUpEffect.ApplyPowerUp(gameObject);
        }

        public bool ConsumedSheild()
        {
            if (!hasShield) return false;
            
            hasShield = false;
            if (ActiveTimedPowerUp != null && ActiveTimedPowerUp.TimedPowerUpEffect is ShieldPowerUpEffect)
            {
                ActiveTimedPowerUp = null;
                return true;
            }
            return false;
        }

        void ApplyTimedPowerUp(TimedPowerUpEffect timedPowerUpEffect)
        {
            ActiveTimedPowerUp = new ActiveTimedPowerUp(timedPowerUpEffect);
        }
        
        void Update()
        {
            if (ActiveTimedPowerUp == null) return;
            
            ActiveTimedPowerUp.Tick(Time.deltaTime);

            if (!ActiveTimedPowerUp.IsExpired) return;
            
            ActiveTimedPowerUp.TimedPowerUpEffect.RemovePowerUp(gameObject);
            ActiveTimedPowerUp = null;
        }

        public void EnableShield()
        {
            hasShield = true;
        }

        public void DisableShield()
        {
            hasShield = false;
        }
    }
}