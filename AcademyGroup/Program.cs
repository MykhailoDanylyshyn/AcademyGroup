using AcademyGroupLibrary;
using System;
using System.Text;


    class Main_Class
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Academy_Group group = new Academy_Group();

            //group.Add(new Student("Іван", "Петренко", 18, "0991112233", 88.5, "P-21"));
            //group.Add(new Student("Марія", "Коваль", 19, "0972223344", 95.2, "P-21"));
            //group.Add(new Student("Олег", "Бондар", 20, "0935556677", 76.8, "P-22"));
            //group.Add(new Student("Анна", "Шевченко", 18, "0664445566", 91.4, "P-21"));
            //group.Add(new Student("Дмитро", "Мельник", 21, "0507778899", 69.3, "P-23"));

            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== МЕНЮ ===");
                    Console.WriteLine("1. Додати студента");
                    Console.WriteLine("2. Видалити студента");
                    Console.WriteLine("3. Редагувати студента");
                    Console.WriteLine("4. Показати всіх студентів");
                    Console.WriteLine("5. Пошук студента");
                    Console.WriteLine("6. Сортування");
                    Console.WriteLine("7. Клонування");
                    Console.WriteLine("8. foreach");
                    Console.WriteLine("9. Зберегти XML");
                    Console.WriteLine("10. Завантажити XML");
                    Console.WriteLine("11. Зберегти JSON");
                    Console.WriteLine("12. Завантажити JSON");
                    //Console.WriteLine("13. Зберегти SOAP");
                    //Console.WriteLine("14. Завантажити SOAP");
                    Console.WriteLine("0. Вихід");

                    Console.Write("Ваш вибір: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddStudent(group);
                            break;

                        case "2":
                            Console.Write("Прізвище: ");
                            group.Remove(Console.ReadLine());
                            break;

                        case "3":
                            EditStudent(group);
                            break;

                        case "4":
                            group.Print();
                            break;

                        case "5":
                            Console.Write("Прізвище: ");
                            Student st = group.Search(Console.ReadLine());

                            if (st != null)
                                st.Print();
                            else
                                Console.WriteLine("Не знайдено.");

                            break;

                        case "6":

                            Console.WriteLine("1 - Прізвище");
                            Console.WriteLine("2 - Вік");
                            Console.WriteLine("3 - GPA");
                            Console.WriteLine("4 - Група");

                            string sort = Console.ReadLine();

                            switch (sort)
                            {
                                case "1":
                                    group.Sort(new Student.SortBySurname());
                                    break;

                                case "2":
                                    group.Sort(new Student.SortByAge());
                                    break;

                                case "3":
                                    group.Sort(new Student.SortByGPA());
                                    break;

                                case "4":
                                    group.Sort(new Student.SortByGroupNumber());
                                    break;
                            }

                            Console.WriteLine("Відсортовано.");
                            break;

                        case "7":

                            Academy_Group clone =
                                (Academy_Group)group.Clone();

                            Console.WriteLine("Клон:");
                            clone.Print();

                            break;

                        case "8":

                            foreach (Student s in group)
                            {
                                s.Print();
                            }

                            break;

                        case "9":

                            group.SaveXML("group.xml");
                            Console.WriteLine("XML збережено.");
                            break;

                        case "10":

                            group = Academy_Group.LoadXML("group.xml");
                            Console.WriteLine("XML завантажено.");
                            break;

                        case "11":

                            group.SaveJSON("group.json");
                            Console.WriteLine("JSON збережено.");
                            break;

                        case "12":

                            group = Academy_Group.LoadJSON("group.json");
                            Console.WriteLine("JSON завантажено.");
                            break;

                        //case "13":

                        //    group.SaveSOAP("group.soap");
                        //    Console.WriteLine("SOAP збережено.");
                        //    break;

                        //case "14":

                        //    group = Academy_Group.LoadSOAP("group.soap");
                        //    Console.WriteLine("SOAP завантажено.");
                        //    break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Невірний вибір.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }
        }

        static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Порожнє поле.");
            }
        }

        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Помилка.");
            }
        }

        static double ReadDouble(string message)
        {
            double value;

            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Помилка.");
            }
        }

        static void AddStudent(Academy_Group group)
        {
            string name = ReadString("Ім'я: ");
            string surname = ReadString("Прізвище: ");
            int age = ReadInt("Вік: ");
            string phone = ReadString("Телефон: ");
            double gpa = ReadDouble("GPA: ");
            string groupNum = ReadString("Група: ");

            group.Add(new Student(
                name,
                surname,
                age,
                phone,
                gpa,
                groupNum));

            Console.WriteLine("Студента додано.");
        }

        static void EditStudent(Academy_Group group)
        {
            string surname =
                ReadString("Прізвище студента: ");

            Console.WriteLine("Нові дані:");

            string name = ReadString("Ім'я: ");
            string newSurname = ReadString("Прізвище: ");
            int age = ReadInt("Вік: ");
            string phone = ReadString("Телефон: ");
            double gpa = ReadDouble("GPA: ");
            string groupNum = ReadString("Група: ");

            group.Edit(surname,
                new Student(name,
                newSurname,
                age,
                phone,
                gpa,
                groupNum));

            Console.WriteLine("Оновлено.");
        }
    }