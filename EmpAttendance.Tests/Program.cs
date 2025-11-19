using System;
using System.Security.Cryptography;
using System.Text;
using EmpAttendance.Auth.Api.Security;

namespace PasswordHasherTestConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPasswordHasher hasher = new Pbkdf2PasswordHasher();

            Console.WriteLine("=== Тесты хеширования паролей ===");

            TestPasswords(hasher);
            TestSamePasswordDifferentHashes(hasher);

            Console.WriteLine();
            Console.WriteLine("Тестирование завершено. Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void TestPasswords(IPasswordHasher hasher)
        {
            var passwords = new[]
            {
                "123456",
                "Password1!",
                "Qwerty123$",
                "ОченьСекретныйПароль123!",
                ""
            };

            foreach (var pwd in passwords)
            {
                RunTest($"Verify(true/false) для пароля \"{(pwd == "" ? "<empty>" : pwd)}\"", () =>
                {
                    var hash = hasher.Hash(pwd);

                    if (!hasher.Verify(pwd, hash))
                        throw new Exception("Verify вернул false для правильного пароля.");

 
                    var wrong = pwd + "_wrong";
                    if (pwd != "")
                    {
                        if (hasher.Verify(wrong, hash))
                            throw new Exception("Verify вернул true для неправильного пароля.");
                    }
                });
            }
        }

        // Проверка, что один и тот же пароль даёт разные хеши, но оба корректно проходят Verify
        static void TestSamePasswordDifferentHashes(IPasswordHasher hasher)
        {
            const string password = "SamePasswordForTwoHashes";

            RunTest("Два хеша для одного пароля разные, но оба проходят Verify", () =>
            {
                var hash1 = hasher.Hash(password);
                var hash2 = hasher.Hash(password);

                if (hash1 == hash2)
                    throw new Exception("Два хеша совпали – похоже, не используется соль.");

                if (!hasher.Verify(password, hash1))
                    throw new Exception("Verify не прошёл для первого хеша.");

                if (!hasher.Verify(password, hash2))
                    throw new Exception("Verify не прошёл для второго хеша.");
            });
        }

        static void RunTest(string name, Action test)
        {
            try
            {
                test();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[OK]   " + name);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[FAIL] " + name);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("       " + ex.Message);
            }
            finally
            {
                Console.ResetColor();
            }
        }

    }




}
