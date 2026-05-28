using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetToDoProject
{
    public class Address
    {
        public string? City { get; set; }
        public string? Street { get; set; }
        public int? House { get; set; }
        public int? Flat { get; set; }

    }

    

    public static class CityList
    {
        public static string[] Cities()
        {
            return new string[]
            {
                "Москва",
                "Санкт-Петербург",
                "Казань",
                "Тула",
                "Воронеж",
                "Калуга",
                "Орел",
                "Новгород",
                "Ярославль",
            };
        }
    }
}
