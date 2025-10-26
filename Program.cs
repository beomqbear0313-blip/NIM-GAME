namespace NIM_GAME
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入石頭數量：");
            string str1 = Console.ReadLine();
            int a = Convert.ToInt32(str1);
            Console.WriteLine("您是先手，您是否會贏？" + (CanWinNim(a) ? "會" : "不會"));

            bool CanWinNim(int n)
            {

                //1. 輸入
                // int n 石頭數

                //2. 處理
                //如果石頭數是4的倍數，先手必輸
                //如果石頭不是4的倍數，可以透過拿1~3顆，讓對手拿到4的倍數的石頭，因此先手必勝。
                bool willWin;
                int remainder;

                remainder = n % 4;
                willWin = (remainder == 0) ? false : true;

                //3. 輸出
                // 將先手是否會贏的結果傳回
                bool result;
                result = willWin;
                return result;
            }
            }
        }
    }
