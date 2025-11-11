using Pokemon.Creature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Core
{
    public class PokemonFactory
    {
        static public BaseCreature CreateCreature(string name, CreatureStatus status)
        {
            switch(status.Type)
            {
                case CreatureType.Fire:
                    return new FireType(name, status);
                case CreatureType.Water:
                    return new WaterType(name, status);
                case CreatureType.Grass:
                    return new GrassType(name, status);
                default:
                    throw new ArgumentException("Unknown Creature Type");
            }
        }
    }
}
