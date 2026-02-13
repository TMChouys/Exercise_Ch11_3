using System;

abstract class Shape  // 抽象類別
{
    public double X;
    public double Y;
    public abstract double Area();
}
interface IPerimeter  // 介面
{
    double Perimeter();
}
class Rectangle : Shape, IPerimeter
{
    public double Width;
    public double Height;
    // 建構子
    public Rectangle(double x, double y, double w, double h)
    {
        X = x;
        Y = y;
        Width = w;
        Height = h;
    }
    // 成員方法: 實作抽象方法Area()
    public override double Area()
    {
        return (Width * Height);
    }
    // 成員方法: 實作介面方法Perimeter()
    public double Perimeter()
    {
        return (2 * (Width + Height));
    }
}
