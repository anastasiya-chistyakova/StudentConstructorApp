using System;
using System.Windows.Forms;

namespace StudentConstructorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Создаем трех студентов разными конструкторами
            Student student1 = new Student();                    // Без параметров
            Student student2 = new Student("Мария");             // С одним параметром
            Student student3 = new Student("Мария", 20);         // С двумя параметрами

            // Выводим информацию
            listBox1.Items.Add("=== РЕЗУЛЬТАТ ===");
            listBox1.Items.Add("");

            listBox1.Items.Add("Студент 1 (конструктор без параметров):");
            student1.PrintInfo(listBox1);
            listBox1.Items.Add("");

            listBox1.Items.Add("Студент 2 (конструктор с одним параметром):");
            student2.PrintInfo(listBox1);
            listBox1.Items.Add("");

            listBox1.Items.Add("Студент 3 (конструктор с двумя параметрами):");
            student3.PrintInfo(listBox1);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}