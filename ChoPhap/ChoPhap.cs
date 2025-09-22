using BaitapOOP3.Thucan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOP3.ChoPhap
{
    public class ChoPhap : Cho.Cho, IChosan.IChoSan
    {
        public void SanMoi()
        {
            Console.WriteLine("Chó Pháp cũng thích săn mồi");
        }

        public override void Sua()
        {
            Console.WriteLine("Ghê Ghê");
        }
        public void An(Pate pate)
        { 
            Console.WriteLine("Chó Pháp thích ăn pate có hương vị: " + pate.GetXuatsu());
        }
    }
}
