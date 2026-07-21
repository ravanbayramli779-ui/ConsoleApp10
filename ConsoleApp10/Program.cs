using System;

namespace AlarmSafetySystem
{
    public class AlarmSystem
    {
        public event EventHandler? AlarmStarted;

        public void StartAlarm()
        {
            Console.WriteLine("\n🚨 ALARM AKTİVLEŞDİ!");

            AlarmStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    public class SmsService
    {
        public void OnAlarmStarted(object? sender, EventArgs e)
        {
            Console.WriteLine(
                "📱 SMS Service: Mesul şexslere xeberdarlıq SMS-i gönderildi."
            );
        }
    }

    public class SecurityService
    {
        public void OnAlarmStarted(object? sender, EventArgs e)
        {
            Console.WriteLine(
                "🛡️ Security Service: Tehlükesizlik emekdaşları hadise yerine gönderildi."
            );
        }
    }

    public class FireDepartment
    {
        public void OnAlarmStarted(object? sender, EventArgs e)
        {
            Console.WriteLine(
                "🚒 Fire Department: Yanğınsöndürme briqadasına melumat verildi."
            );
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            AlarmSystem alarmSystem = new AlarmSystem();

            SmsService smsService = new SmsService();
            SecurityService securityService = new SecurityService();
            FireDepartment fireDepartment = new FireDepartment();

            bool isSmsSubscribed = false;
            bool isSecuritySubscribed = false;
            bool isFireDepartmentSubscribed = false;

            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu(
                    isSmsSubscribed,
                    isSecuritySubscribed,
                    isFireDepartmentSubscribed
                );

                Console.Write("Seçiminizi daxil edin: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        if (!isSmsSubscribed)
                        {
                            alarmSystem.AlarmStarted +=
                                smsService.OnAlarmStarted;

                            isSmsSubscribed = true;

                            Console.WriteLine(
                                "SMS Service abune edildi."
                            );
                        }
                        else
                        {
                            alarmSystem.AlarmStarted -=
                                smsService.OnAlarmStarted;

                            isSmsSubscribed = false;

                            Console.WriteLine(
                                "SMS Service abunelikden çıxarıldı."
                            );
                        }

                        break;

                    case "2":
                        if (!isSecuritySubscribed)
                        {
                            alarmSystem.AlarmStarted +=
                                securityService.OnAlarmStarted;

                            isSecuritySubscribed = true;

                            Console.WriteLine(
                                "Security Service abune edildi."
                            );
                        }
                        else
                        {
                            alarmSystem.AlarmStarted -=
                                securityService.OnAlarmStarted;

                            isSecuritySubscribed = false;

                            Console.WriteLine(
                                "Security Service abunelikden çıxarıldı."
                            );
                        }

                        break;

                    case "3":
                        if (!isFireDepartmentSubscribed)
                        {
                            alarmSystem.AlarmStarted +=
                                fireDepartment.OnAlarmStarted;

                            isFireDepartmentSubscribed = true;

                            Console.WriteLine(
                                "Fire Department abune edildi."
                            );
                        }
                        else
                        {
                            alarmSystem.AlarmStarted -=
                                fireDepartment.OnAlarmStarted;

                            isFireDepartmentSubscribed = false;

                            Console.WriteLine(
                                "Fire Department abunelikden çıxarıldı."
                            );
                        }

                        break;

                    case "4":
                        alarmSystem.StartAlarm();
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Proqram dayandırıldı.");
                        break;

                    default:
                        Console.WriteLine("Yanlış seçim etdiniz.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void ShowMenu(
            bool isSmsSubscribed,
            bool isSecuritySubscribed,
            bool isFireDepartmentSubscribed
        )
        {
            Console.WriteLine("========== ALARM SİSTEMİ ==========");

            Console.WriteLine(
                $"1. SMS Service [{GetStatus(isSmsSubscribed)}]"
            );

            Console.WriteLine(
                $"2. Security Service [{GetStatus(isSecuritySubscribed)}]"
            );

            Console.WriteLine(
                $"3. Fire Department [{GetStatus(isFireDepartmentSubscribed)}]"
            );

            Console.WriteLine("4. Alarmı işe sal");
            Console.WriteLine("0. Exit");
            Console.WriteLine("===================================");
        }

        static string GetStatus(bool isSubscribed)
        {
            return isSubscribed ? "Abunedir" : "Abune deyil";
        }
    }
}