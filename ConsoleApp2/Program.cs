using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class User
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; }


        public string GetUserInfo()
        {
            return $"{Username} ({Email})";
        }


        private bool CanBuy(decimal price)
        {
            return Balance >= price;
        }
    }
}


