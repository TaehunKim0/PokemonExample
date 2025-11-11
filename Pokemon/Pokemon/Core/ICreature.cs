using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Creature
{
    public interface ICreature
    {
        void Attack(ICreature target);
        void TakeDamage(int damage);
        CreatureType GetCreatureType();
        bool IsAlive();
    }
}
