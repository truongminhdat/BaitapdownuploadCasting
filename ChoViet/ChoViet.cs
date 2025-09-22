using BaitapOOP3.Thucan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOP3.ChoViet
{
    public class ChoViet: Cho.Cho,IChosan.IChoSan
    {
        public override void Sua()
        {
            Console.WriteLine("Chó Việt sủa: Gâu gâu");
        }
        public void SanMoi()
        {
            Console.WriteLine("Chó Việt săn mồi");
        }
        public  void AnXuong(Shit shit)
        {
            Console.WriteLine("Chó Việt thích ăn shit màu: " + shit.GetMausac() + "có trọng lượng :" + shit.GetTrongluong);
        }
    }
}
