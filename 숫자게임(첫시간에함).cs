using System;

namespace NumberGuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int targetNumber = random.Next(1, 101);
            int userGuess = 0;
            int count = 0;

            Console.WriteLine("================================");
            Console.WriteLine("   🎮 UP & DOWN 숫자 게임 🎮   ");
            Console.WriteLine("   (1부터 100 사이의 숫자)      ");
            Console.WriteLine("================================");

            while (userGuess != targetNumber)
            {
                Console.Write("\n숫자를 입력하세요: ");

                // 1. null 경고 해결: ReadLine() 뒤에 !를 붙여 null이 아님을 보장합니다.
                string? input = Console.ReadLine();

                // 2. 입력값이 비어있거나 숫자가 아닌 경우 처리
                if (string.IsNullOrEmpty(input) || !int.TryParse(input, out userGuess))
                {
                    Console.WriteLine("❌ 숫자가 아닙니다! 다시 입력해주세요.");
                    continue;
                }

                count++;

                // 3. 비교 로직
                if (userGuess < 1 || userGuess > 100)
                {
                    Console.WriteLine("⚠️ 1에서 100 사이의 숫자만 입력하세요.");
                }
                else if (userGuess < targetNumber)
                {
                    Console.WriteLine("☝️ [UP] 더 큰 숫자입니다!");
                }
                else if (userGuess > targetNumber)
                {
                    Console.WriteLine("👇 [DOWN] 더 작은 숫자입니다!");
                }
                else
                {
                    Console.WriteLine("\n🎉 축하합니다! 정답입니다!");
                    Console.WriteLine($"📊 시도 횟수: {count}번");
                }
            }

            Console.WriteLine("\n아무 키나 누르면 종료됩니다...");
            Console.ReadKey();
                  }
    }
}