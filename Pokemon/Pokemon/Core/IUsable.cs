using Pokemon.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Item
{
    public interface IUsable
    {
        void Use(Character character);
    }
}
