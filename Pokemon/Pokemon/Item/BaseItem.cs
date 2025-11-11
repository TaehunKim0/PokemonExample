using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon.Item
{
    public class BaseItem
    {
        public string Name { get; private set; }

        public BaseItem(string name)
        {
            Name = name;
        }
    }
}
