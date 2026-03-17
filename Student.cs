using System.Windows.Forms;

namespace StudentConstructorApp
{
    public class Student
    {
        // Поля класса
        private string name;
        private int age;

        // Конструктор без параметров
        public Student()
        {
            name = "Иван";
            age = 18;
        }

        // Конструктор с одним параметром
        public Student(string name)
        {
            this.name = name;
            this.age = 18;
        }

        // Конструктор с двумя параметрами
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        // Метод для вывода информации
        public void PrintInfo(ListBox listBox)
        {
            listBox.Items.Add($"Имя: {name}, Возраст: {age}");
        }
    }
}