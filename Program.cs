using System;
using System.Linq;
namespace IPadressaion
{
    class Program
    {
        static bool IsValid(string ipAdress) // проверка ввода  
        {
            if (string.IsNullOrWhiteSpace(ipAdress)) return false; //если ввод или ноль возвращает false
            int dotCount = ipAdress.Count(c => c == '.');// подсчёт количества точек в строке 
            if (dotCount != 3) return false;//если точек не 3 возвращает false
            string[] parts = ipAdress.Split('.');//создаёт массив строк, состоящий из строк между точек исходного массива
            if (parts.Length != 4) return false;//если строк не 4, возвращает false
            foreach (string part in parts)// проверка строк в массиве
            {
                if (string.IsNullOrEmpty(part)) return false;//если строка пустое или отсуствует возвращает false
                if (!part.All(char.IsDigit)) return false;//если не все символы строки-числа, возвращает false
                if (part.Length > 1 && part[0] == '0') return false;//если строка больше 1 символа и начинается с нуля, возвращает false
                if (!int.TryParse(part, out int number)) return false;//если строку можно преобразовать в число, создаёт переменную и записывает туда значение, иначе возвращает false
                if ((number < 0) || (number > 255)) return false;// если число меньше нуля или больше 255 возвращает false
            }
            return true;
        }
        static string MaxAdress(string input) // нахождение максимального номера комьютера в сети
        {
            string clean = input.Replace(".", "");//создаёт новую строку без точек
            int lastOne = clean.LastIndexOf("1");//находит позицию последней единицы в строке и записывает в переменную LastOne,если единиц нет записывает -1

            if (lastOne == -1) return input;//если lastOne равна единице возвращает изначальную строку

            char[] chars = clean.ToCharArray();//создаёт массив из символов строки

            for (int i = lastOne + 1; i < chars.Length - 1; i++)//проходит по массиву символов и после позиции последней единицы заменяет все символы на единицы
            {
                chars[i] = '1';
            }

            if (lastOne < chars.Length - 1)//если позиция последней единицы меньше чем длина массива-1 то заменяет последний символ массива на 0
                chars[chars.Length - 1] = '0';
            return string.Join(".",
                new string(chars).Substring(0, 8),
                new string(chars).Substring(8, 8),
                new string(chars).Substring(16, 8),
                new string(chars).Substring(24, 8));//обратно объединяет массив в строку с разделением по точкам и возвращает её
        }
        static int CountZeros(string input)// счёт количества нулей в строке
        {
            int count = 0;
            foreach (char c in input) // проходит по строке и считает количество нулей
            {
                if (c == '0') count++;
            }
            return count;//возвращает количество нулей
        }
        static string BinarySum(string str1, string str2)// создаёт новую строку в формате двоичного IP адреса,каждый символ которой - логическое произведение символов этой же позиции из вводных массивов
        {
            char[] result = new char[35];// создаёт строку

            for (int i = 0; i < str1.Length; i++)// заполняет строку по позициям
            {
                if (str1[i] == '.')//если символ i-той позиции в первой строке - точке, то заполняет i-тую позицию в новой строке точкой
                {
                    result[i] = '.';
                    continue;
                }
                result[i] = (str1[i] == '1' && str2[i] == '1') ? '1' : '0';//заполняет i-тый символ в новом массиве логическим произведением i-тых символов двух изначальных массивов
            }
            return new string(result);// возвращает результат
        }
        static string ConvertIpToBinary(string ipAdress) //перевод IP адреса/маски сети в двоичный вид
        {
            string[] parts = ipAdress.Split('.'); //создаёт массив чисел из массива без точек
            string[] binaryParts = new string[4];// создаёт новый пустой массив в 4 элемента
            for (int i = 0; i < 4; i++)
            {
                if (byte.TryParse(parts[i], out byte octet))
                {
                    binaryParts[i] = Convert.ToString(octet, 2).PadLeft(8, '0');//конвертирует число в двочиный вид, если оно меньше 8 символов- заполняет нулями ведущие символы до 8 символов
                }
            }
            return string.Join(".", binaryParts);//объединяет числа в строку, с разделителем-точкой

        }
        static void Main(string[] args)
        {

            // ввод данных и запись их в переменные
            Console.WriteLine("Введите  IP адрес!");
            string Address = (Console.ReadLine());
            Console.WriteLine("Введите маску подсети!");
            string Mask = (Console.ReadLine());
            //проверка ввода на валидность
            if (false == (IsValid(Address) && IsValid(Mask)))
            {
                Console.WriteLine("Ввод неликвиден!Нажмите любую кнопку для выхода");
                Console.ReadKey();
                Environment.Exit(0);

            }
            else if (ConvertIpToBinary(Mask).Contains("01"))
            {
                Console.WriteLine("Ввод неликвиден!Нажмите любую кнопку для выхода");
                Console.ReadKey();
                Environment.Exit(0);
            }
            //конвертация маски и IP в двоичный вид
            string BinMask = ConvertIpToBinary(Mask);
            string BinAdress = ConvertIpToBinary(Address);
            //нахождения адреса сети и максимального адреса в сети
            string NetAdress = BinarySum(BinAdress, BinMask);
            string MaxAdr = MaxAdress(NetAdress);
            //нахождение битов хоста
            int Host = CountZeros(BinMask);
            //нахождение битов хоста и вывод
            Console.WriteLine("Максимальное количество IP адресов!");
            Console.WriteLine((int)(Math.Pow(2, Host)) - 2);
            //вывод
            Console.WriteLine("IP адрес !");
            Console.WriteLine(BinAdress);
            Console.WriteLine("Маска подсети!");
            Console.WriteLine(BinMask);
            Console.WriteLine("Адрес сети!");
            Console.WriteLine(NetAdress);
            Console.WriteLine("Максимальный IP адрес !");
            Console.WriteLine(MaxAdr);
        }
    }
}