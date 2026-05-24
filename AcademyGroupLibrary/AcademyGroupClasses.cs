using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
//using System.Runtime.Serialization.Formatters.Soap;
using System.Xml.Serialization;

namespace AcademyGroupLibrary
{
    [Serializable]
    [DataContract]
    public class Person
    {
        protected string name;
        protected string surname;
        protected int age;
        protected string phone;

        [DataMember]
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        [DataMember]
        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        [DataMember]
        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        [DataMember]
        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public Person()
        {
            name = "Name";
            surname = "Surname";
            age = 0;
            phone = "noPhone";
        }

        public Person(string Name, string Surname, int Age, string Phone)
        {
            name = Name;
            surname = Surname;
            age = Age;
            phone = Phone;
        }

        public virtual void Print()
        {
            Console.Write("{0,-10} {1,-15} | (вік {2,3}) | тел.{3}",
                Name, Surname, Age, Phone);
        }
    }

    [Serializable]
    [DataContract]
    public class Student : Person
    {
        protected double grade_point_average;
        protected string group_number;

        [DataMember]
        public double GPA
        {
            get { return grade_point_average; }
            set { grade_point_average = value; }
        }

        [DataMember]
        public string GroupNumber
        {
            get { return group_number; }
            set { group_number = value; }
        }

        public Student() : base() { }

        public Student(string name, string surname, int age, string phone,
                            double gpa, string groupNumber)
            : base(name, surname, age, phone)
        {
            GPA = gpa;
            GroupNumber = groupNumber;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine(" | GPA: {0} | Група: {1}", GPA, GroupNumber);
        }

        public class SortBySurname : IComparer
        {
            int IComparer.Compare(object obj1, object obj2)
            {
                return ((obj1 as Student).surname)
                    .CompareTo((obj2 as Student).surname);
            }
        }

        public class SortByAge : IComparer
        {
            int IComparer.Compare(object obj1, object obj2)
            {
                return ((obj1 as Student).age)
                    .CompareTo((obj2 as Student).age);
            }
        }

        public class SortByGPA : IComparer
        {
            int IComparer.Compare(object obj1, object obj2)
            {
                return ((obj1 as Student).grade_point_average)
                    .CompareTo((obj2 as Student).grade_point_average);
            }
        }

        public class SortByGroupNumber : IComparer
        {
            int IComparer.Compare(object obj1, object obj2)
            {
                return ((obj1 as Student).group_number)
                    .CompareTo((obj2 as Student).group_number);
            }
        }
    }

    [Serializable]
    [DataContract]
    public class Academy_Group : ICloneable, IEnumerable
    {
        [DataMember]
        private Student[] students;

        [DataMember]
        private int count;

        [DataMember]
        int curpos = -1;

        [DataMember]
        public int Count
        {
            get { return count; }
            set { count = value; }
        }

        public Academy_Group()
        {
            students = new Student[0];
            count = 0;
        }

        public void Add(Student student)
        {
            Student[] newArray = new Student[count + 1];

            for (int i = 0; i < count; i++)
                newArray[i] = students[i];

            newArray[count] = student;

            students = newArray;
            count++;
        }

        public void Remove(string surname)
        {
            int index = -1;

            for (int i = 0; i < count; i++)
            {
                if (students[i].Surname == surname)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1) return;

            Student[] newArray = new Student[count - 1];

            for (int i = 0, j = 0; i < count; i++)
            {
                if (i != index)
                {
                    newArray[j] = students[i];
                    j++;
                }
            }

            students = newArray;
            count--;
        }

        public void Edit(string surname, Student newData)
        {
            for (int i = 0; i < count; i++)
            {
                if (students[i].Surname == surname)
                {
                    students[i].Name = newData.Name;
                    students[i].Surname = newData.Surname;
                    students[i].Age = newData.Age;
                    students[i].Phone = newData.Phone;
                    students[i].GPA = newData.GPA;
                    students[i].GroupNumber = newData.GroupNumber;
                    return;
                }
            }
        }

        public void Print()
        {
            if (count == 0)
            {
                Console.WriteLine("Група порожня.");
                return;
            }

            foreach (Student student in this)
            {
                student.Print();
            }
        }

        public Student Search(string surname)
        {
            for (int i = 0; i < count; i++)
            {
                if (students[i].Surname == surname)
                    return students[i];
            }

            return null;
        }

        public object Clone()
        {
            Academy_Group copy = new Academy_Group();

            for (int i = 0; i < count; i++)
            {
                Student s = students[i];

                Student newStudent = new Student(
                    s.Name,
                    s.Surname,
                    s.Age,
                    s.Phone,
                    s.GPA,
                    s.GroupNumber
                );

                copy.Add(newStudent);
            }

            return copy;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < count; i++)
            {
                yield return students[i];
            }
        }

        public void Sort(IComparer comparer)
        {
            Array.Sort(students, comparer);
        }

        public void SaveXML(string path)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(Academy_Group));

            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                serializer.Serialize(fs, this);
            }
        }

        public static Academy_Group LoadXML(string path)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(Academy_Group));

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                return (Academy_Group)serializer.Deserialize(fs);
            }
        }


        public void SaveJSON(string path)
        {
            DataContractJsonSerializer serializer =
                new DataContractJsonSerializer(typeof(Academy_Group));

            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                serializer.WriteObject(fs, this);
            }
        }

        public static Academy_Group LoadJSON(string path)
        {
            DataContractJsonSerializer serializer =
                new DataContractJsonSerializer(typeof(Academy_Group));

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                return (Academy_Group)serializer.ReadObject(fs);
            }
        }


        //public void SaveSOAP(string path)
        //{
        //    SoapFormatter formatter = new SoapFormatter();

        //    using (FileStream fs = new FileStream(path, FileMode.Create))
        //    {
        //        formatter.Serialize(fs, this);
        //    }
        //}

        //public static Academy_Group LoadSOAP(string path)
        //{
        //    SoapFormatter formatter = new SoapFormatter();

        //    using (FileStream fs = new FileStream(path, FileMode.Open))
        //    {
        //        return (Academy_Group)formatter.Deserialize(fs);
        //    }
        //}
    }
}