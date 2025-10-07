// See https://aka.ms/new-console-template for more information
using InheritanceInClass25;

Console.WriteLine("Hello, World!");

int i = 23; 
Teacher t1 = new Teacher("Poul", "Gade 123", "Prog");

Secretary s1 = new Secretary("Peter", "vej 321", 2000);

Console.WriteLine("Teacher salary " + t1.CalculateSalary());
Console.WriteLine("Secretary salary " + s1.CalculateSalary());

//Den erklærede type     den dynamiske type/aktuell type
Employee e1 = new Teacher("Jane", "Alleen 12", "Dev");
Console.WriteLine("Employee as a teacher " + e1.CalculateSalary());

e1 = new Secretary("Kurt", "Street", 5000);
Console.WriteLine("Employee as a secretary " + e1.CalculateSalary());

//Employee e2 = new Employee("Jette", "Gade 45");

List<Employee> _allEmployees = new List<Employee>();
_allEmployees.Add(s1);
_allEmployees.Add(t1);
//_allEmployees.Add(e2);
Console.WriteLine("Liste af employees");
foreach(Employee e in _allEmployees)
{
    Console.WriteLine(e.CalculateSalary());
}

