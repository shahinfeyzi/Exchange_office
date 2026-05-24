using System;
using System.ServiceModel;
using ExchangeOffice.Service;

namespace ExchangeOffice.ServiceHost
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var host = new System.ServiceModel.ServiceHost(typeof(ExchangeOfficeService)))
            {
                host.Open();
                Console.WriteLine("Exchange Office Service is running.");
                Console.WriteLine("Press Enter to stop the service.");
                Console.ReadLine();
                host.Close();
            }
        }
    }
}
