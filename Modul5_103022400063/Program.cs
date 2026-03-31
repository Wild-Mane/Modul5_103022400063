// See https://aka.ms/new-console-template for more information

using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;

class SimpleDataBase<T>
{
    List <T> storedData = new List<T>();
    List <DateTime> inputDates = new List<DateTime>();

    public SimpleDataBase()
    {
        storedData.Clear();

    }

    public void AddNewData<T>(T data)
    {
        dynamic dataakhir = data;
        storedData.Add(dataakhir);
        inputDates.Add(DateTime.Now);

    }

    public void printAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
           Console.WriteLine("Data " + (i + 1) + "Berisi " + storedData[i] + "Yang disimpan pada waktu UTC: " + inputDates[i] );
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        SimpleDataBase<int> database = new SimpleDataBase<int>();
    
        database.AddNewData<int>(12);
        database.AddNewData<int>(34);
        database.AddNewData<int>(56);

        database.printAllData();   

    }
}