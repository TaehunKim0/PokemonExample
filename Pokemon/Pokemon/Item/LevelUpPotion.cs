using Pokemon.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Item
{
    internal class LevelUpPotion : BaseItem, IUsable
    {
        public LevelUpPotion(string name) : base(name)
        {
        }

        public void Use(Character character)
        {

        }
    }
}
