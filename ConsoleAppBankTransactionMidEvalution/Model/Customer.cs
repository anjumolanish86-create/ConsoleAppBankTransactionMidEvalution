using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankTransactionMidEvalution.Model
{
    // enumerater for the accountype
    public enum AccountType
    {
        current,
        savings,
    }
    
    public class Customer                                     

       // intalizing the customer fields with properties

    {
        public int AccountNumber { get; set; }

        public string CustomerName { get; set; }

        public AccountType AccountType { get; set; }

        public double Balance { get; set; }

        public double MininmumBalance {  get; set; }

        public  string MobileNumber { get; set; }

        public string EmailId { get; set; }

        public int AtmPin { get; set; }

        public bool IsActive { get; set; }


        // parametrized Constructor

        public Customer(int accountNumber, string customerName, AccountType accountType, double balance, double minimumBalance, string mobileNumber,
            string emailId, int atmpin, bool isactive=true)
        {
            AccountNumber = accountNumber;
            CustomerName = customerName;
            AccountType = accountType;
            Balance = balance;
            MininmumBalance = minimumBalance;
            MobileNumber = mobileNumber;
            EmailId = emailId;
            AtmPin = atmpin;
            IsActive = isactive;
            
        }







    }
}
