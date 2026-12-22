namespace StressTesting
{
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.IO;
    using System.Runtime.InteropServices;
    using Microsoft.VisualBasic.Devices;
    using Model;
    using Wrapper;

    /// <summary>
    /// Измеряет работу КОМПАС на одинаковых деталях средней сложности.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запрос на завершение после текущей модели.
        /// </summary>
        private static volatile bool _stop;

        /// <summary>
        /// Запускает серию испытаний. Ноль означает работу до Ctrl+C.
        /// </summary>
        /// <param name="args">Число итераций и путь нового файла CSV.</param>
        /// <returns>Код завершения процесса.</returns>
        [STAThread]
        private static int Main(string[] args)
        {
            int count = 0;
            if (args.Length > 2 || (args.Length > 0 && (!int.TryParse(args[0], out count) || count < 0)))
            {
                Console.Error.WriteLine("StressTesting.exe [число итераций] [новый файл.csv]");
                return 2;
            }

            string path = args.Length == 2 ? args[1] : $"stress-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                _stop = true;
            };

            try
            {
                using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                using (var log = new StreamWriter(file) { AutoFlush = true })
                {
                    Run(count, log);
                }

                return 0;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine(error.Message);
                return 1;
            }
        }

        /// <summary>
        /// Записывает длительность построения и нагрузку за итерацию.
        /// </summary>
        /// <param name="count">Предел числа построений или ноль.</param>
        /// <param name="log">Поток результатов.</param>
        private static void Run(int count, TextWriter log)
        {
            const double bytesPerGiB = 1073741824.0;
            var parameters = new PhoneHolderParameters { FilletEnabled = true };
            parameters.SetValue(ParameterType.Length, 140);
            parameters.SetValue(ParameterType.Width, 90);
            parameters.SetValue(ParameterType.Angle, 52.5);
            parameters.SetValue(ParameterType.GrooveWidth, 11);
            parameters.SetValue(ParameterType.FilletRadius, 3);
            var builder = new PhoneHolderBuilder();
            var system = new ComputerInfo();
            log.WriteLine("iteration;build_ms;ram_gib;cpu_percent");
            Console.WriteLine("Для остановки нажмите Ctrl+C.");
            for (int i = 1; !_stop && (count == 0 || i <= count); i++)
            {
                var before = ReadCpu();
                TimeSpan time = builder.BuildTestModel(parameters);
                var after = ReadCpu();
                long elapsed = after.Total - before.Total;
                if (elapsed <= 0)
                {
                    throw new InvalidOperationException("Не удалось измерить загрузку ЦП.");
                }

                double cpu = 100.0 * (1 - ((double)(after.Idle - before.Idle) / elapsed));
                double memory = (system.TotalPhysicalMemory - system.AvailablePhysicalMemory) / bytesPerGiB;
                string row = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0};{1:F2};{2:F4};{3:F2}",
                    i,
                    time.TotalMilliseconds,
                    memory,
                    cpu);
                log.WriteLine(row);
                Console.WriteLine(row);
            }
        }

        /// <summary>
        /// Читает суммарное время процессоров и время простоя.
        /// </summary>
        /// <returns>Счётчики в единицах по 100 нс.</returns>
        private static (long Total, long Idle) ReadCpu()
        {
            if (!GetSystemTimes(out long idle, out long kernel, out long user))
            {
                throw new Win32Exception();
            }

            return (kernel + user, idle);
        }

        /// <summary>
        /// Получает счётчики Windows. Время ядра включает простой.
        /// </summary>
        /// <param name="idle">Простой.</param>
        /// <param name="kernel">Режим ядра.</param>
        /// <param name="user">Пользовательский режим.</param>
        /// <returns>Успешность чтения.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
    }
}
