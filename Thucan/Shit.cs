using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOP3.Thucan
{
    public class Shit
    {
        public string Mausac { get; set; }
        public int Trongluong { get; set; } 
        public Shit(string mausac, int trongluong)
        {
            Mausac = mausac;
            this.Trongluong = trongluong;
        }
        public string GetMausac()
        {
            return Mausac;
        }
        public int GetTrongluong()
        {
            return Trongluong;
        }
    }
}
