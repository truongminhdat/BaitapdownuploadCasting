using BaitapOOP3.Cho;
using BaitapOOP3.ChoNhat;
using BaitapOOP3.ChoPhap;
using BaitapOOP3.ChoViet;
using BaitapOOP3.IChosan;

class Program
{
    static void Main(string[] args)
    {
        List<Cho> dogs = new List<Cho>();

        Console.Write("Nhập số lượng chó: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Chọn giống chó (1: Việt Nam, 2: Pháp, 3: Nhật): ");
            int choice = int.Parse(Console.ReadLine());

            Cho d = null; // Upcasting
            switch (choice)
            {
                case 1: d = new ChoViet(); break;
                case 2: d = new ChoPhap(); break;
                case 3: d = new ChoNhat(); break;
                default: Console.WriteLine("Sai lựa chọn!"); break;
            }

            if (d != null) dogs.Add(d);
        }

        // Xuất: tất cả chó sủa
        foreach (Cho d in dogs)
        {
            Console.Write($"{d} sủa: ");
            d.Sua();

            // Downcasting: ép về ISmellCriminal
            if (d is IChoSan choSan)
            {
                choSan.SanMoi();
            }
        }
    }
}
