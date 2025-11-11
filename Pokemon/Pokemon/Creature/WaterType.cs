using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Creature
{
    public class WaterType : BaseCreature
    {
        public WaterType(string name, CreatureStatus status) : base(name, status)
        {
            status.Type = CreatureType.Water;
        }

        public override void Attack(ICreature target)
        {
            int ResultDamage = this._status.Dmg;

            switch(target.GetCreatureType())
            {
                case CreatureType.Water:
                    Console.WriteLine("효과가 별로인 듯하다...");
                    ResultDamage = (int)(ResultDamage * 0.5);
                    break;
                case CreatureType.Fire:
                    Console.WriteLine("효과가 굉장했다!");
                    ResultDamage = (int)(ResultDamage * 2);
                    break;

                default:
                    break;
            }

            target.TakeDamage(ResultDamage);
        }
    }
}
