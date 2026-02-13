using System.Drawing;

namespace Exercise_Ch11_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape s;        // 抽象類別的物件變數
            Rectangle r;    // 類別的物件變數
                            // 建立Rectangle物件
            Rectangle r1 = new Rectangle(5.0, 15.0, 6.0, 5.0);
            Shape r2 = new Rectangle(10.0, 10.0, 8.0, 9.0);
            IPerimeter r3 = new Rectangle(15.0, 15.0, 4.0, 8.0);
            // 顯示長方形r1的資料
            Console.WriteLine("== 長方形r1的資料 ==");
            Console.WriteLine("X,Y座標:" + r1.X + "," + r1.Y);
            Console.WriteLine("---寬/高:" + r1.Width + "/" +
            r1.Height);
            Console.WriteLine("面積:" + r1.Area());
            Console.WriteLine("---周長" + r1.Perimeter());
            // 顯示長方形r2的資料, 檢查是否為Rectangle物件
            Console.WriteLine("== 長方形r2的資料 ==");
            if (r2 is Rectangle)
                Console.WriteLine(" ->r2是Rectangle物件");
            r = (Rectangle)r2;   // 型別轉換
            Console.WriteLine("寬/高:" + r.Width + "/" + r.Height);
            Console.WriteLine("面積:" + r2.Area());
            Console.WriteLine("---周長" + r.Perimeter());
            // 顯示長方形r3的資料, 檢查是否為Rectangle物件
            Console.WriteLine("== 長方形r3的資料 ==");
            if (r3 is Rectangle)
                Console.WriteLine(" ->r3是Rectangle物件");
            s = (Shape)r3;  // 型別轉換
            Console.WriteLine("X,Y座標:" + s.X + "," + s.Y);
            r = (Rectangle)r3;  // 型別轉換
            Console.WriteLine("---寬/高:" + r.Width + "/" +
            r.Height);
            Console.WriteLine("面積:" + s.Area());
            Console.Read();

        }
    }
}
