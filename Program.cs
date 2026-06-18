using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Assignment_10._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //10.1.1
            List<Customer> customers = new List<Customer>
            {
            new Customer
            {
                CustomerID = "JSmith123",
                FirstName = "John",
                LastName = "Smith",
                Email = "JSmith@gmail.com",
                PhoneNumber = 1234567890
            },
            new Customer
            {
                CustomerID = "JSmith234",
                FirstName = "Jane",
                LastName = "Smith",
                Email = "JaneSmith@gmail.com",
                PhoneNumber = 2345678901
            },
            new Customer
            {
                CustomerID = "JRambo556",
                FirstName = "John",
                LastName = "Rambo",
                Email = "JRambo@gmail.com",
                PhoneNumber = 3456789012
            },
            new Customer
            {
                CustomerID = "CNorris123",
                FirstName = "Chuck",
                LastName = "Norris",
                Email = "CNorris@gmail.com",
                PhoneNumber = 4567890123
            },
            new Customer
            {
                CustomerID = "FGlennanne762",
                FirstName = "Fiona",
                LastName = "Glennanne",
                Email = "FGlennanne@gmail.com",
                PhoneNumber = 5678901234
            },
            };

            string jsonpath = @"C:\MSSA\Assignment10_1.txt";

            Console.WriteLine("JSON Serialization");
            if (File.Exists(jsonpath))
            {
                File.Delete(jsonpath);
            }
            FileStream fs = new FileStream(jsonpath, FileMode.CreateNew, FileAccess.Write);
            JsonSerializer.Serialize(fs, customers);
            fs.Close();
            Console.WriteLine("JSON serialization completed.");

            FileStream file = new FileStream(jsonpath, FileMode.Open, FileAccess.Read);
            List<Customer>? deserializedCustomers = JsonSerializer.Deserialize<List<Customer>>(file);
            foreach (Customer customer in deserializedCustomers)
            {
                Console.WriteLine($"Deserialize customer: {customer.CustomerID}, {customer.FirstName}, {customer.LastName}, {customer.Email}, {customer.PhoneNumber}");
            }
            file.Close();
            Console.WriteLine("JSON deserialization completed.");

            string xmlpath = @"C:\MSSA\Assignment10_1.txt";
            Console.WriteLine("XML Serialization");
            fs = new FileStream(xmlpath, FileMode.Create, FileAccess.Write);
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Customer>));
            xmlSerializer.Serialize(fs, customers);
            fs.Close();
            Console.WriteLine("Xml Serialization Completed.");

            FileStream readFile = new FileStream(xmlpath, FileMode.Open, FileAccess.Read);
            List<Customer> deserializedCustomers1 = (List<Customer>)xmlSerializer.Deserialize(readFile);
            foreach (Customer customer in deserializedCustomers1)
            {
                Console.WriteLine($"Deserialized Customer: {customer.CustomerID}, {customer.FirstName}, {customer.LastName}, {customer.Email}, {customer.PhoneNumber}, ");
            }
            readFile.Close();

            //10.1.2

            List<string> parenthesisList = new List<string>();
            string currentString = "";
            int n = 4;
            int open = 0;
            int close = 0;

            GenerateParenthesis(currentString, n, open, close);
            foreach (string str in parenthesisList)
            {
                Console.Write(str + " ");
            }

            void GenerateParenthesis(string currentString, int n, int open, int close)
            {
                if (currentString.Length == n * 2)
                {
                    parenthesisList.Add(currentString);
                    return;
                }
                if (open < n)
                {
                    GenerateParenthesis(currentString + "(", n, open + 1, close);
                }
                if (open > close)
                {
                    GenerateParenthesis(currentString + ")", n, open, close + 1);
                }
            }
        }
    }
}
