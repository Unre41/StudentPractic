using StudentPractic;

Student student1 = new Student("Азамат", 23, 9.1);
Student student2 = new Student("Иван", 19, 7.3);
Student student3 = new Student("Анна", 20, 5.2);

student1.PrintInfo();
Console.WriteLine("Оценка: " + student1.Evaluate());
Console.WriteLine();

student2.PrintInfo();
Console.WriteLine("Оценка: " + student2.Evaluate());
Console.WriteLine();s

student3.PrintInfo();
Console.WriteLine("Оценка: " + student3.Evaluate());
Console.WriteLine("Повышаем средний балл...");
student3.IncreaseGrade(1.5);
student3.PrintInfo();
Console.WriteLine("Новая оценка: " + student3.Evaluate());

Console.ReadLine();