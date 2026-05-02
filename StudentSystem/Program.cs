using StudentSystem.Service;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        new StudentService().Run();
    }
}