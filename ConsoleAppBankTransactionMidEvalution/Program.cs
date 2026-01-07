using ConsoleAppBankTransactionMidEvalution.Model;
using ConsoleAppBankTransactionMidEvalution.Repositres;

namespace ConsoleAppBankTransactionMidEvalution
{
  
    
        internal class Program
        {
          static void Main(string[] args)
        {

        

        
                IBank bank = new BankCrudOperations();
                int choice = 0;

                while (choice != 5)
                {
                    Console.Clear();

                    Console.WriteLine("===== Banking Management System =====");
                    Console.WriteLine("1. Add Customer");
                    Console.WriteLine("2. List All Customers");
                    Console.WriteLine("3. Get Specific Customer");
                    Console.WriteLine("4. Delete Customer");
                    Console.WriteLine("5. Exit");
                    Console.Write("Enter your choice: ");

                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            bank.AddCustomer();
                            break;

                        case 2:
                            bank.ListCustomer();
                            break;

                        case 3:
                            Console.Write("Enter Account Number: ");
                            int accNo = int.Parse(Console.ReadLine());
                            bank.GetSpecificCustomer(accNo);
                            break;

                        case 4:
                            Console.Write("Enter Account Number: ");
                            int delAccNo = int.Parse(Console.ReadLine());
                            bank.DeleteCustomer(delAccNo);
                            break;

                        case 5:
                            Console.WriteLine("Exiting application...");
                            Console.ReadKey();
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Try again.");
                            Console.ReadKey();
                            break;
                    }

                    // Pause before showing menu again
                    if (choice != 5)
                    {
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                    }
                }
            }
        }
    } 





