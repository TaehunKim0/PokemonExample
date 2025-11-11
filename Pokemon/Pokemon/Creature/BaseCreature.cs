using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Pokemon.Creature
{
    public enum CreatureType
    {
        Fire,
        Water,
        Grass
    }

    public struct CreatureStatus
    {
        public int Hp;
        public int MaxHp;
        public int Level;
        public int Exp;
        public int MaxExp;
        public int Dmg;
        public CreatureType Type;

        public CreatureStatus(int maxHp, int level, int exp, int maxExp, int dmg, CreatureType type)
        {
            MaxHp = maxHp;
            Hp = maxHp;
            Level = level;
            Exp = exp;
            MaxExp = maxExp;
            Dmg = dmg;
            Type = type;
        }
    }

    public class BaseCreature : ICreature
    {
        public string Name { get; private set; }
        protected CreatureStatus _status;

        public BaseCreature(string name , CreatureStatus status)
        {
            Name = name;
            _status = status;
        }

        // begin ICreature interface~~
        public virtual void Attack(ICreature target)
        {
            int ResultDamage = _status.Dmg;
            target.TakeDamage(ResultDamage);
        }

        public bool IsAlive()
        {
            return _status.Hp > 0;
        }

        public CreatureType GetCreatureType()
        {
            return _status.Type;
        }

        public virtual void TakeDamage(int damage)
        {
            _status.Hp -= damage;
        }
        // ~~End ICreature interface

        public void GainExperience(int exp)
        {
            _status.Exp += exp;
            Console.WriteLine($"{Name}이(가) {exp} 경험치를 획득했습니다!");

            // 레벨업 체크 (100 경험치마다)
            if (_status.Exp >= _status.MaxExp)
            {
                LevelUp();
            }
        }

        public void LevelUp()
        {
            _status = new CreatureStatus(_status.MaxHp * 2, _status.Level + 1, 0, _status.Exp * 2, _status.Dmg * 2, _status.Type);
        }

        public void ShowStatus()
        {
            Console.WriteLine($"[{Name}] Lv.{_status.Level} | HP: {_status.Hp}/{_status.MaxHp} | 데미지 : {_status.Dmg} | 타입: {_status.Type} | EXP: {_status.Exp}/{_status.MaxExp}");
        }

    
    }
}
