using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CRUD_Lapitan
{
    public partial class MainWindow : Window
    {
        public List<Employee> Employeee { get; }
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Title { get; set; }
            public string Department { get; set; }
            public decimal Salary { get; set; }
        }
        public MainWindow()
        {
            InitializeComponent();

            Employeee = new List<Employee>
            {
                new Employee { Id = 1, Name = "Anna Mari Lapitan", Title = "Student Assistant", Department = "BasicEd Library", Salary = 7500000},
                new Employee { Id = 2, Name = "Jhon Bubblegum", Title = "Assistant", Department = "Library", Salary = 75000}
            };
            this.DataContext = this;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if(NameUser.Text != " " && TitleUser.Text != " " && DepartmentUser.Text != " " && SalaryUser.Text != " ")
                {
                    Employeee.Add(new Employee
                    {
                        Id = int.Parse(IdUser.Text),
                        Name = NameUser.Text,
                        Title = TitleUser.Text,
                        Department = DepartmentUser.Text,
                        Salary = decimal.Parse(SalaryUser.Text)
                    });
                    Employees.Items.Refresh();

                    IdUser.Text = " ";
                    NameUser.Text = " ";
                    TitleUser.Text = " ";
                    DepartmentUser.Text = " ";
                    SalaryUser.Text = " ";
                }

            }
            catch (FormatException)
            {
                MessageBox.Show("Please fill in all field correctly");
            }
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            Employee selectEmployee = Employees.SelectedItem as Employee;
            if (selectEmployee != null)
            {
                Employeee.Remove(selectEmployee);
                Employees.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select an employee to remove");
            }
        }

        private void UpdateClick(object sender, RoutedEventArgs e)
        {

        }

        private void ClearClick(object sender, RoutedEventArgs e)
        {
            IdUser.Text = " ";
            NameUser.Text = " ";
            TitleUser.Text = " ";
            DepartmentUser.Text = " ";
            SalaryUser.Text = " ";
        }
    }
}
