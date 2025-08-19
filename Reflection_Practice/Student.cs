using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflection_Practice
{
    internal class Student
    {
       public string Name { get; set; }
        public int Id { get; set; }
        public int RegNo {  get; set; }
        private string PhoneNo {  get; set; }

        public string GetInfo()
        {
            return "Name :"+Name+"Id :"+Id+"RegisNo :"+RegNo+"Phone NO:"+PhoneNo;
        }
    }
}
