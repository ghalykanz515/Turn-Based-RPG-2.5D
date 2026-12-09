using System;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Core;
using RPGTest.Core.Events;
using RPGTest.Data;
using RPGTest.UI.BattleUI;

namespace RPGTest.Battle
{
    public class BattleUnit : MonoBehaviour
    {
        [Header("Player Unit")]
        public string unitName;
        public bool isPlayerTeam;

        [Header("UI Ref")]
        public BattleHUD battleHUD;
        public PlayerActionMenu actionMenu;

        [Header("Animation & Movement")]
        public Animator animator;
        public Vector3 startPosition;

        [Space]
        [Header("Combat Settings")]
        public Transform projectileSpawnPoint;
        public Transform projectileTargetPoint;

        private static readonly Vector3 DamagePopupOffset = new Vector3(0, 1.5f, 0);
        private static readonly Vector3 DefaultHitOffset = new Vector3(0, 0.5f, 0);

        public CharacterData myDataRef;

        public CharacterRuntime Stats { get; private set; }

        public int CurrentHP
        {
            get { return Stats.CurrentHP; }
        }
        
        public int CurrentMP
        {
            get { return Stats.CurrentMP; }
        }
        
        public int MaxHP
        {
            get { return Stats.MaxHP; }
        }
        
        public int MaxMP
        {
            get { return Stats.MaxMP; }
        }
        
        public int AttackPower
        {
            get { return Stats.AttackPower; }
        }
        
        public int Speed
        {
            get { return Stats.Speed; }
        }
        
        public bool IsDead
        {
            get { return Stats.IsDowned; }
        }

        public Vector3 HitPoint
        {
            get
            {
                if (projectileTargetPoint != null)
                {
                    return projectileTargetPoint.position;
                }
        
                return transform.position + DefaultHitOffset;
            }
        }
        
        public Vector3 ProjectileOrigin
        {
            get
            {
                if (projectileSpawnPoint != null)
                {
                    return projectileSpawnPoint.position;
                }
        
                return transform.position + DefaultHitOffset;
            }
        }

        public event Action<int, int> HealthChanged;
        public event Action<int, int> ManaChanged;
        public event Action Died;

        public Action OnAnimationHit;
        public Action OnAnimationFinished;

        public void ExecuteHitEvent()
        {
            OnAnimationHit?.Invoke();
        }

        public void ExecuteAnimationFinishedEvent()
        {
            OnAnimationFinished?.Invoke();
        }

        public void SetupUnit(CharacterRuntime stats, bool isPlayer, BattleSystem manager)
        {
            Stats = stats;
            myDataRef = stats.Data;
            unitName = stats.Name;
            isPlayerTeam = isPlayer;

            if (isPlayerTeam && Stats.IsDowned)
            {
                Stats.Revive();
            }

            startPosition = transform.position;

            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (battleHUD != null)
            {
                battleHUD.Bind(this);
            }

            if (isPlayerTeam && actionMenu != null)
            {
                actionMenu.SetupMenu(manager);
            }
        }

        public bool TakeDamage(int dmg, bool playHitAnim = true)
        {
            Stats.TakeDamage(dmg);

            EventBus<UnitDamagedEvent>.Publish(new UnitDamagedEvent(transform.position + DamagePopupOffset, dmg));
            HealthChanged?.Invoke(CurrentHP, MaxHP);

            if (IsDead)
            {
                if (animator != null) animator.SetBool(AnimParams.IsDead, true);
                Died?.Invoke();
            }
            else if (playHitAnim && animator != null)
            {
                animator.SetTrigger(AnimParams.Hit);
            }

            return IsDead;
        }

        public void Heal(int amount)
        {
            Stats.Heal(amount);
            HealthChanged?.Invoke(CurrentHP, MaxHP);
        }

        public void GainMP(int amount)
        {
            Stats.GainMP(amount);
            ManaChanged?.Invoke(CurrentMP, MaxMP);
        }

        public void UseMP(int amount)
        {
            Stats.SpendMP(amount);
            ManaChanged?.Invoke(CurrentMP, MaxMP);
        }
    }
}
