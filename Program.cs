//**************************************************************************
//* Практическая работа № 17                                               *
//* Выполнила: Скороходова К.С., группа 2 ИСП                              *
//* Задание: составить программу с использованием классов наследования     *
//**************************************************************************
using System;
using System.Linq;

namespace pr17
{
    abstract class Hobby
    {
        protected string name;
        protected double initialBudget;
        protected double wallet;
        protected double totalSpent;
        protected double joyPercent;
        protected int stepCount;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Wallet
        {
            get { return wallet; }
            set { wallet = value; }
        }

        public double TotalSpent
        {
            get { return totalSpent; }
            protected set { totalSpent = value; }
        }

        public double JoyPercent
        {
            get { return joyPercent; }
            protected set
            {
                if (value < 0) joyPercent = 0;
                else if (value > 100) joyPercent = 100;
                else joyPercent = value;
            }
        }

        public Hobby()
        {
            Console.WriteLine("---Сработал конструктор. Это абстрактное хобби---");
        }

        ~Hobby()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("---Сработал деструктор. Объект-родитель будет уничтожен.---");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        public abstract double SpendMoney(double quantity);

        public virtual void PrintInfo()
        {
            Console.WriteLine($"\n--- Итоговый отчет ---");
            Console.WriteLine($"Хобби: {Name}");
            Console.WriteLine($"Совершено трат: {stepCount}");
            Console.WriteLine($"Всего вложено денег: {TotalSpent} руб.");
            Console.WriteLine($"Остаток в кошельке: {Wallet} руб.");
            Console.WriteLine($"Итоговый процент радости: {JoyPercent}%");
        }

        public void InputInfo()
        {
            while (true)
            {
                Console.Write("Введите название хобби: ");
                string inputName = Console.ReadLine();

                if (String.IsNullOrEmpty(inputName))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Название хобби не может быть пустым!\n");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else if (!inputName.All(Char.IsLetter))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Название хобби должно содержать только буквы!\n");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    Name = inputName;
                    break;
                }
            }

            double startBudget;
            while (true)
            {
                Console.Write("Сколько денег у вас в кошельке на это хобби (руб.)? ");
                if (!Double.TryParse(Console.ReadLine(), out startBudget) || startBudget <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Бюджет должен быть положительным числом!\n");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    break;
                }
            }

            initialBudget = startBudget;
            Wallet = startBudget;
            TotalSpent = 0;
            JoyPercent = 100;
            stepCount = 0;

            Console.WriteLine($"\nСтартовый уровень радости от хобби: {JoyPercent}%");
            Console.WriteLine("--- Вкладываем деньги (введите 0, чтобы остановиться) ---");

            while (Wallet > 0)
            {
                Console.Write($"\nВ кошельке: {Wallet} руб. \nРадость: {JoyPercent}%. Сколько рублей хотите потратить? ");
                if (!Double.TryParse(Console.ReadLine(), out double spend))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Вы ввели некорректную сумму!");
                    Console.ForegroundColor = ConsoleColor.Black;
                    continue;
                }

                if (spend == 0)
                {
                    Console.WriteLine("Вы вовремя остановились!");
                    break;
                }

                if (spend < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Сумма траты должна быть больше 0!");
                    Console.ForegroundColor = ConsoleColor.Black;
                    continue;
                }

                if (spend > Wallet)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: Недостаточно средств! В кошельке осталось всего {Wallet} руб.");
                    Console.ForegroundColor = ConsoleColor.Black;
                    continue;
                }

                spend = Math.Round(spend, 2);
                double lostJoy = SpendMoney(spend);
                Console.WriteLine($"\nПотрачено {spend} руб. Радость снизилась на {lostJoy} % и теперь составляет {JoyPercent} %.");

                if (Wallet == 0)
                {
                    Console.WriteLine("\nДеньги в кошельке закончились! Радость упала ровно до 0%!");
                }
            }
        }
    }

    class ClassicHobby : Hobby
    {
        public ClassicHobby(string name, double budget) : base()
        {
            Name = name;
            initialBudget = budget;
            Wallet = budget;
            TotalSpent = 0;
            JoyPercent = 100;
            stepCount = 0;
        }

        ~ClassicHobby()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"---Сработал деструктор. Объект-наследник будет уничтожен.---");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        public override double SpendMoney(double quantity)
        {
            quantity = Math.Round(quantity, 2);
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Сумма траты должна быть больше 0!");

            if (quantity > Wallet)
                throw new InvalidOperationException($"Недостаточно средств! В кошельке всего {Wallet} руб.");

            stepCount++;
            double oldJoy = JoyPercent;

            Wallet = Math.Round(Wallet - quantity, 2);
            TotalSpent = Math.Round(TotalSpent + quantity, 2);

            if (Wallet == 0)
            {
                JoyPercent = 0;
            }
            else
            {
                double ratio = Wallet / initialBudget;
                JoyPercent = Math.Round(100 * Math.Pow(ratio, 2), 2);
            }

            return Math.Round(oldJoy - JoyPercent, 2);
        }

        public double GetAverageSpend()
        {
            return stepCount == 0 ? 0 : Math.Round(TotalSpent / stepCount, 2);
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Средняя трата: {GetAverageSpend()} руб.");
        }
    }

    internal class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.Title = "Практическая работа № 17";
            Console.ForegroundColor = ConsoleColor.White;

            bool repeat = true;

            while (repeat)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Здравствуйте!");
                Console.ForegroundColor = ConsoleColor.Black;

                try
                {
                    Hobby myHobby = new ClassicHobby("Без названия", 0);
                    myHobby.InputInfo();
                    myHobby.PrintInfo();
                }
                catch (FormatException fex)
                {
                    HandleError(fex);
                }
                catch (ArgumentOutOfRangeException rangeex)
                {
                    HandleError(rangeex);
                }
                catch (InvalidOperationException opex)
                {
                    HandleError(opex);
                }
                catch (ArgumentException argex)
                {
                    HandleError(argex);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                while (true)
                {
                    Console.Write("\nХотите запустить программу заново? (да/нет): ");
                    string answer = Console.ReadLine()?.Trim().ToLower();

                    if (answer == "да")
                    {
                        repeat = true;
                        break;
                    }
                    else if (answer == "нет")
                    {
                        repeat = false;
                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ошибка: Введите 'да' или 'нет'!");
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                }
            }
            Console.WriteLine("Программа завершена");
            Console.ReadKey();
        }
    }
}
