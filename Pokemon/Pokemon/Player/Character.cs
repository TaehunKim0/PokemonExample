using Pokemon.Creature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Player
{
    public class Character
    {
        private BaseCreature _startingPokemon;
        private Inventory _inventory;

        public Character(BaseCreature startingPokemon)
        {
            _startingPokemon = startingPokemon;
            _inventory = new Inventory(this);
        }

        public Inventory Inventory => _inventory; // 읽기 전용
        public BaseCreature StartingPokemon => _startingPokemon; // 읽기 전용

    }
}
