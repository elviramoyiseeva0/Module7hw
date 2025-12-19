//interface ICalc
//{
//    int Less(int valueToCompare);
//    int Greater(int valueToCompare);
//}

//class Array : ICalc
//{
//    private int[] arr_;
//    private int size_;

//    public Array(int size)
//    {
//        size_ = size;
//        arr_ = new int[size_];
//    }

//    public void Set()
//    {
//        for (int i = 0; i < size_; i++)
//        {
//            Console.Write("arr" + i + ": ");
//            arr_[i] = int.Parse(Console.ReadLine());
//        }
//    }

//    public void Get()
//    {
//        for (int i = 0; i < size_; i++)
//        {
//            Console.Write(arr_[i] + " ");
//        }
//        Console.WriteLine();
//    }

//    public int Less(int valueToCompare)
//    {
//        int count = 0;

//        for (int i = 0; i < size_; i++)
//        {
//            if (arr_[i] < valueToCompare)
//            {
//                count++;
//            }
//        }

//        return count;
//    }

//    public int Greater(int valueToCompare)
//    {
//        int count = 0;

//        for (int i = 0; i < size_; i++)
//        {
//            if (arr_[i] > valueToCompare)
//            {
//                count++;
//            }
//        }

//        return count;
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Array array = new Array(5);

//        array.Set();
//        array.Get();

//        Console.Write("enter value to compare: ");
//        int value = int.Parse(Console.ReadLine());

//        Console.WriteLine("less: " + array.Less(value));
//        Console.WriteLine("greater: " + array.Greater(value));
//    }
//}


using System;

interface IOutput2
{
    void ShowEven();
    void ShowOdd();
}

class Array : IOutput2
{
    private int[] arr_;
    private int size_;

    public Array(int size)
    {
        size_ = size;
        arr_ = new int[size_];
    }

    public void Set()
    {
        for (int i = 0; i < size_; i++)
        {
            Console.Write("arr" + i + ": ");
            arr_[i] = int.Parse(Console.ReadLine());
        }
    }

    public void Get()
    {
        for (int i = 0; i < size_; i++)
        {
            Console.Write(arr_[i] + " ");
        }
        Console.WriteLine();
    }

    public void ShowEven()
    {
        for (int i = 0; i < size_; i++)
        {
            if (arr_[i] % 2 == 0)
            {
                Console.Write(arr_[i] + " ");
            }
        }
        Console.WriteLine();
    }

    public void ShowOdd()
    {
        for (int i = 0; i < size_; i++)
        {
            if (arr_[i] % 2 != 0)
            {
                Console.Write(arr_[i] + " ");
            }
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Array array = new Array(5);

        array.Set();
        array.Get();

        Console.WriteLine("even values:");
        array.ShowEven();

        Console.WriteLine("odd values:");
        array.ShowOdd();
    }
}
