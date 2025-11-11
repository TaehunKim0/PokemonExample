using Pokemon.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Item
{
    public class HealthPotion : BaseItem, IUsable
    {
        public HealthPotion(string name) : base(name)
        {

        }

        public void Use(Character character)
        {

        }
    }
}
