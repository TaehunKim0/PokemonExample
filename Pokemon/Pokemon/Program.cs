using Pokemon.Core;
using Pokemon.Creature;
using Pokemon.Item;
using Pokemon.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace Pokemon
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("    포켓몬 스타일 전투 게임");
            Console.WriteLine(" C# 및 객체지향 4대 원칙 학습용");
            Console.WriteLine("====================================\n");

            GameLoop(SelectStartingPokemon());
        }

        private static void GameLoop(BaseCreature selectedCreature)
        {
            Console.WriteLine("게임을 시작합니다! \n");

            // 1. 캐릭터 생성 및 스타팅 포켓몬 설정
            Character myCharacter = new Character(selectedCreature);
            Console.WriteLine("캐릭터 생성");
            Console.WriteLine($"당신의 스타팅 포켓몬은 {myCharacter.StartingPokemon.Name} 입니다.");

            // 2. 캐릭터에게 아이템 주기
            HealthPotion healthPotion = new HealthPotion("HealthPotion");
            myCharacter.Inventory.AddItem(healthPotion, 1);

            LevelUpPotion levelUpPotion = new LevelUpPotion("LevelUpPotion");
            myCharacter.Inventory.AddItem(levelUpPotion, 2);

            MasterBadge beginnerBadge = new MasterBadge("BeginnerBadge");
            myCharacter.Inventory.AddItem(beginnerBadge, 1);

            Console.WriteLine("\n");
            myCharacter.Inventory.ShowAllItemName();

            // 3. 야생 포켓몬과 전투
            BattleWithVarietyPokemon(myCharacter);

            // 4. 모든 아이템 사용
            Console.WriteLine("\n");
            myCharacter.Inventory.UseAllItem();
        }


        private static BaseCreature SelectStartingPokemon()
        {
            Console.WriteLine("스타팅 포켓몬을 선택하세요:");
            Console.WriteLine("1. 파이리 (불 타입)");
            Console.WriteLine("2. 꼬부기 (물 타입)");
            Console.WriteLine("3. 이상해씨 (풀 타입)");
            Console.Write("\n선택 (1-3): ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            BaseCreature selectedCreature = null;

            switch (choice)
            {
                case "1":
                    selectedCreature = PokemonFactory.CreateCreature("파이리", new CreatureStatus(40, 1, 0, 100, 20, CreatureType.Fire));
                    break;
                case "2":
                    selectedCreature = PokemonFactory.CreateCreature("꼬부기", new CreatureStatus(40, 1, 0, 100, 20, CreatureType.Water));
                    break;
                case "3":
                    selectedCreature = PokemonFactory.CreateCreature("이상해씨", new CreatureStatus(40, 1, 0, 100, 20, CreatureType.Grass));
                    break;
                default:
                    break;
            }

            if (selectedCreature != null)
            {
                Console.WriteLine($"{selectedCreature.Name}을(를) 선택했습니다!");
                selectedCreature.ShowStatus();

                return selectedCreature;
            }

            return null;
        }
        private static void BattleWithVarietyPokemon(Character character)
        {
            var MyPokemon = character.StartingPokemon;

            Console.WriteLine("\n\n");
            Console.WriteLine("야생 포켓몬과 배틀");

            var VarietyPokemon = PokemonFactory.CreateCreature("냄새꼬", new CreatureStatus(40, 1, 0, 100, 20, CreatureType.Grass));
            Console.WriteLine($"야생 포켓몬 {VarietyPokemon.Name} 이 나타났다!");

            while (MyPokemon.IsAlive() && VarietyPokemon.IsAlive())
            {
                Console.WriteLine("1. 공격");
                Console.WriteLine("2. 내 포켓몬 상태 확인");
                Console.Write("\n선택 (1-2): ");
                string action = Console.ReadLine();

                switch (action)
                {
                    case "1":
                        Console.WriteLine($"{MyPokemon.Name} 가 {VarietyPokemon.Name} 에게 공격!");
                        MyPokemon.Attack(VarietyPokemon);

                        Thread.Sleep(1000);
                        VarietyPokemon.ShowStatus();
                        break;
                    case "2":
                        Console.WriteLine("내 포켓몬 상태를 확인합니다!");
                        MyPokemon.ShowStatus();
                        break;
                    default:
                        Console.WriteLine("잘못된 선택입니다.");
                        break;
                }

                if (VarietyPokemon.IsAlive())
                {
                    Thread.Sleep(2000);
                    Console.WriteLine($"{VarietyPokemon.Name} 가 {MyPokemon.Name} 에게 공격!");
                    VarietyPokemon.Attack(MyPokemon);
                    MyPokemon.ShowStatus();
                }

                Thread.Sleep(3000);
            }

            if (MyPokemon.IsAlive())
            {
                Console.WriteLine($"\n야생 포켓몬 {VarietyPokemon.Name} 을(를) 쓰러뜨렸다!");
                MyPokemon.GainExperience(50);
                MyPokemon.ShowStatus();
            }
            else
            {
                Console.WriteLine($"\n{MyPokemon.Name} 이(가) 쓰러졌다... 게임 오버.");
            }
        }
    }
}

/* 
==================== 학습 포인트 정리 ====================

1. 캡슐화 (Encapsulation)
   - Creature 클래스의 private 필드들 _status
   - 내부 구현을 숨기고 필요한 것만 공개
   - 데이터 무결성 보장
   - Public 메서드로 상태 변경 및 조회

2. 상속 (Inheritance)
   - Creature 추상 클래스를 상속받는 FireType, WaterType, GrassType
   - 공통 기능은 부모에서, 특화 기능은 자식에서 구현
   - 코드 재사용성 향상

3. 다형성 (Polymorphism)
   - Attack() 메서드를 각 타입별로 다르게 구현 (오버라이딩)
   - ICreature 인터페이스로 다양한 타입을 동일하게 처리
   - 같은 메서드 호출이지만 다른 동작 수행

4. 추상화 (Abstraction)
   - ICreature 인터페이스: 크리처의 필수 행동만 정의
   - Creature 추상 클래스: 공통 구현 + 추상 메서드
   - 복잡한 세부사항을 숨기고 핵심만 표현

*/
