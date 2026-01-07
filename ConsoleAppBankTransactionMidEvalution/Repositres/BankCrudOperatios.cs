using ConsoleAppBankTransactionMidEvalution.Model;
using ConsoleAppBankTransactionMidEvalution.Repositres;
using ConsoleAppBankTransactionMidEvalution.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankTransactionMidEvalution.Repositres
{
    // It contains all CRUD operations related to Customer
     public  class BankCrudOperations : IBank
    {
        // Dictionary to store customers
        
        private Dictionary<int, Customer> customers = new Dictionary<int, Customer>();

        //  ADD CUSTOMER 
       
        
        public void AddCustomer()
        {
            try
            {
                // Read account number from user
                Console.Write("Enter Account Number: ");
                string accInput = Console.ReadLine();

                // Validate account number
                Validation.ValidateAccountNumber(accInput);
                int accountNumber = int.Parse(accInput);

                // Check if account already exists
                if (customers.ContainsKey(accountNumber))
                {
                    Console.WriteLine("Account number already exists.");
                    Console.ReadKey();
                    return;
                }

                // Read and validate customer name
                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();
                Validation.ValidateCustomerName(name);

                // Read account type
                Console.Write("Enter Account Type (Savings / Current): ");
                string accTypeInput = Console.ReadLine();

                // Convert string to enum
                AccountType accountType;
                if (!Enum.TryParse(accTypeInput, true, out accountType))
                {
                    Console.WriteLine("Invalid Account Type.");
                    Console.ReadKey();
                    return;
                }

                
                Console.Write("Enter Balance: ");
                string balanceInput = Console.ReadLine();
                Validation.ValidateBalance(balanceInput);
                double balance = double.Parse(balanceInput);

                // Read minimum balance
                Console.Write("Enter Minimum Balance: ");
                double minimumBalance = double.Parse(Console.ReadLine());

                // Read and validate mobile number
                Console.Write("Enter Mobile Number: ");
                string mobile = Console.ReadLine();
                Validation.ValidateMobileNumber(mobile);

                // Read email
                Console.Write("Enter Email Id: ");
                string email = Console.ReadLine();

                // Read ATM pin
                Console.Write("Enter ATM Pin: ");
                int atmPin = int.Parse(Console.ReadLine());

                // Create Customer object
                Customer customer = new Customer(
                    accountNumber,
                    name,
                    accountType,
                    balance,
                    minimumBalance,
                    mobile,
                    email,
                    atmPin
                );

                // Add customer to dictionary
                customers.Add(accountNumber, customer);

                Console.WriteLine("Customer added successfully.");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                // Handle validation or runtime errors
                Console.WriteLine("Error: " + ex.Message);
                Console.ReadKey();
            }
        }

        //  DELETE CUSTOMER 
       
        public void DeleteCustomer(int accountNumber)
        {
           
            if (!customers.ContainsKey(accountNumber))
            {
                Console.WriteLine("Account number not found.");
                Console.ReadKey();
                return;
            }

            // Get customer object
            Customer customer = customers[accountNumber];


            if (!customer.IsActive)
            {
                Console.WriteLine("Customer already inactive.");
                Console.ReadKey();
                return;
            }

         
            customer.IsActive = false;
            Console.WriteLine("Customer marked as inactive.");
            Console.ReadKey();
        }

        //  GET SPECIFIC CUSTOMER 
        
        public void GetSpecificCustomer(int accountNumber)
        {
            if (!customers.ContainsKey(accountNumber))
            {
                Console.WriteLine("Account number not found.");
                Console.ReadKey();
                return;
            }

            Customer customer = customers[accountNumber];

            Console.WriteLine("Account Number : " + customer.AccountNumber);
            Console.WriteLine("Name           : " + customer.CustomerName);
            Console.WriteLine("Type           : " + customer.AccountType);
            Console.WriteLine("Balance        : " + customer.Balance);
            Console.WriteLine("Status         : " +
                (customer.IsActive ? "Active" : "Inactive"));

            Console.ReadKey();
        }

        //  LIST ALL CUSTOMERS 
        
        public void ListCustomer()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers available.");
                Console.ReadKey();
                return;
            }

            foreach (var item in customers)
            {
                Customer customer = item.Value;

                Console.WriteLine("Account : " + customer.AccountNumber);
                Console.WriteLine("Name    : " + customer.CustomerName);
                Console.WriteLine("Status  : " +
                    (customer.IsActive ? "Active" : "Inactive"));
                Console.WriteLine("------------------------");
            }

            Console.ReadKey();
        }

        public void UpdateCustomer()
        {
            throw new NotImplementedException();
        }
    }
}
 

    