using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOP3.Thucan
{
    public class CucXuong
    {
        public string Nguongoc { get; set; }
        public int Size { get; set; }
        public DateTime Thoihan { get; set; }
        public CucXuong(string nguongoc, int size , DateTime thoihan)
        {
            Nguongoc = nguongoc;
            Size = size;
            Thoihan = thoihan;
        }
        public String GetNguongoc()
        {
            return Nguongoc;
        }
        public int GetSize()
        {
            return Size;
        }
        public DateTime GetThoihan()
        {
            return Thoihan;
        }
    }
}
