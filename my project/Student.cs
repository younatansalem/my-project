using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace my_project
{
    internal class Student
    {
       private string Name;
         private int Age;
        private int kita;

        public Student(string name, int age, int kita)
        {
            Name = name;
            Age = age;
            this.kita = kita;
        }
        public int getKita()
        {
            return kita;
        }
     //   public string getName()
     //   {
      //      return Name;
       // }
        public int getAge()
        {
            return Age;
        }
        public void setKita(int kita)
        {
            this.kita = kita;
        }
      //  public void setName(string name)
      //  {
       //     Name = name;
        //}

        public void setAge(int age)
        {
            Age = age;
        }
    }
}
