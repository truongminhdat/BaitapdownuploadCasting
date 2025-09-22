using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOP3.Thucan
{
    public class Pate
    {   public string Nguongoc { get; set; }
        public int Xuatsu { get; set; }
        public DateTime Thoihan { get; set; }
        public Pate(string nguongoc, int xuatsu, DateTime thoihan)
        {
            Nguongoc = nguongoc;
            Xuatsu = xuatsu;
            Thoihan = thoihan;
        }
        public String GetNguongoc()
        {
            return Nguongoc;
        }
        public int GetXuatsu()
        {
            return Xuatsu;
        }
        public DateTime GetThoihan()
        {
            return Thoihan;
        }
    }
}
