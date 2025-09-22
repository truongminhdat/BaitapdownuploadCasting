using BaitapOOP3.Thucan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOP3.Cho
{
    public abstract class Cho : Dongvatcovu.Dongvatcovu    
    {
        public abstract void Sua();
        public void An(CucXuong thucan)
        {
            Console.WriteLine("Cho ăn thực ăn có nguồn gốc: " + thucan.GetNguongoc());
        }
    }
}
