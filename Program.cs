using System;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace SP_Project_0
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.Run(new SimplePrimeForm());
        }
    }

    public class SimplePrimeForm : Form
    {
        //елементи вікна
        TextBox txtStart = new TextBox { Top = 10, Left = 10, Text = "2", Width = 80 };
        TextBox txtEnd = new TextBox { Top = 40, Left = 10, Width = 80 };
        Button btnStart = new Button { Text = "Старт", Top = 70, Left = 10, Width = 70 };
        Button btnStop = new Button { Text = "Стоп", Top = 70, Left = 90, Width = 70 };
        TextBox txtOut = new TextBox { Top = 100, Left = 10, Width = 250, Height = 200, Multiline = true, ScrollBars = ScrollBars.Vertical };
        
        bool isRunning = false;

        public SimplePrimeForm()
        {
            this.Text = "Прості числа (Мінімум)";
            this.Height = 350;

            this.Controls.AddRange(new Control[] { txtStart, txtEnd, btnStart, btnStop, txtOut });

            btnStart.Click += (s, e) => 
            {
                isRunning = true;
                Task.Run(() => GeneratePrimes()); //запуск в окремому потоці
            };

            btnStop.Click += (s, e) => isRunning = false;
        }

        void GeneratePrimes()
        {
            long start = long.TryParse(txtStart.Text, out long st) ? st : 2;
            long end = long.TryParse(txtEnd.Text, out long en) ? en : long.MaxValue;

            for (long current = start; current <= end && isRunning; current++)
            {
                if (IsPrime(current))
                {
                    Invoke(new Action(() => txtOut.AppendText(current + " ")));
                    System.Threading.Thread.Sleep(20);
                }
            }
        }

        bool IsPrime(long n)
        {
            if (n < 2) return false;
            for (long i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }
    }
}
