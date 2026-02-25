using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormBL.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Fullname => $"{Firstname} {Surname}";
    }
}
