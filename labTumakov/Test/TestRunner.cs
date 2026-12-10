using System.Reflection;
using labTumakov.Test;

namespace labTumakov.Class
{
    public class TestRunner
    {
        public static bool RunTests(object testObject)
        {
            Type type = testObject.GetType();

            MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            int passed = 0;
            int failed = 0;

            foreach (MethodInfo method in methods)
            {
                TestAttribute attribute = method.GetCustomAttribute<TestAttribute>();

                if (attribute == null)
                    continue;

                for (int i = 0; i < attribute.Repetitions; i++)
                {
                    try
                    {
                        method.Invoke(testObject, null);
                        Console.WriteLine($"{method.Name}: тест пройден");
                        passed++;
                    }
                    catch (TargetInvocationException)
                    {
                        Console.WriteLine( $"{method.Name}: {attribute.FailureMessage}");
                        failed++;
                        break;
                    }
                    catch (Exception)
                    {
                        Console.WriteLine( $"{method.Name}: {attribute.FailureMessage}");
                        failed++;
                        break;
                    }
                }
            }

            Console.WriteLine("Результаты тестирования:");
            Console.WriteLine($"Пройдено: {passed}");
            Console.WriteLine($"Не пройдено: {failed}");

            return failed == 0 && passed > 0;
        }
    }
}
