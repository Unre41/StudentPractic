namespace StudentPractic
{
    public class Student(string name, int age, double averageGrade)
    {
        private string name = name;
        private int age = age;
        private double averageGrade = averageGrade;

        #region setters
        public void SetName(string name) => this.name = name;
        public void SetAge(int age) => this.age = age;
        public void SetAverageGrade(double grade) => this.averageGrade = grade;
        #endregion

        #region getters
        public string GetName() => name;
        public int GetAge() => age;
        public double GetAverageGrade() => averageGrade;
        #endregion

        #region methods
        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {name}, Возраст: {age}, Средний балл: {averageGrade}");
        }

        public string Evaluate()
        {
            if (averageGrade > 8) return "Отлично";
            if (averageGrade >= 6) return "Хорошо";
            if (averageGrade >= 4) return "Удовлетворительно";
            return "Неудовлетворительно";
        }

        public void IncreaseGrade(double value)
        {
            averageGrade += value;
            if (averageGrade > 10) averageGrade = 10;
        }
        #endregion
    }
}
