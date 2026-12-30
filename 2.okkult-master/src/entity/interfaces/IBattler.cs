using System.Collections.Generic;
using Godot;

namespace Okkult.Entity
{
    public interface IBattler : IEntity, IStateMachine
    {
        bool IsHoveredOver { get; set; }
        bool IsSelected { get; set; }

        int Hp { get; set; }
        int MaxHp { get; set; }

        int Mana { get; set; }
        int MaxMana { get; set; }

        int Atk { get; set; }
        int Def { get; set; }
        int Mag { get; set; }
        int Spd { get; set; }

        // the target of a given attack
        IBattler Target { get; set; }

        Dictionary<string, int> Stats { get; set; } // the stats of the battler

        bool IsDead { get; set; }

        void Attack(); // called when the battler attacks
        void Defend(); // called when the battler defends
        void Magic(); // called when the battler uses magic
        void Run(); // called when the battler runs
        void Die(); // called when the battler dies

        void TakeDamage(int damage);

        public delegate void OnDamagedEventHandler(int damage);
    }
}
