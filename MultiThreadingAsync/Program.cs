using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreadingAsync
{
    /*
     * Multithreading: Asynchronous programming
     * Task:Represents an asynchronous operation.
     * async:Marks a method as asynchronous.
     * await:Pauses execution until the awaited task completes
     * without blocking the thread.
     */
    class AsyncDemo
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Main started");

            string result = await DownloadDataAsync();
            //DownloadDataAsync runs asynchronously
            //await Task.Delay(3000) simulates a long
            //running task(like fetching data)
            //The main method does not block it stays responsive.

            Console.WriteLine($"Result {result}");
            Console.WriteLine("Main ended");

        }
        static async Task<string> DownloadDataAsync()
        {
            Console.WriteLine("Download started..");
            await Task.Delay(3000);//simulates a 3 sec delary

            Console.WriteLine("Downlaoding finished");
            return "Data from server";
        }
    }
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //    }
    //}
}
