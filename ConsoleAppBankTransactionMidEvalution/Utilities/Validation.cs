using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankTransactionMidEvalution.Utilities
{
    
    
        public static class Validation
        {
            // 1. Account Number: 9 digits, only numbers
            public static void ValidateAccountNumber(string accountNumber)
            {
                if (accountNumber.Length != 9 || !accountNumber.All(char.IsDigit))
                {
                    throw new Exception("Account Number must be  9 digits and numeric only.");
                }
            }

            // 2. Mobile Number 10 digits, only numbers
            public static void ValidateMobileNumber(string mobileNumber)
            {
                if (mobileNumber.Length != 10 || !mobileNumber.All(char.IsDigit))
                {
                    throw new Exception("Mobile Number must be exactly 10 digits and numeric only.");
                }
            }

            // 3. Customer Name: max 30 characters
            public static void ValidateCustomerName(string customerName)
            {
                if (string.IsNullOrWhiteSpace(customerName) || customerName.Length > 30)
                {
                    throw new Exception("Customer Name must not be empty and should be less   30 characters.");
                }
            }

            // 4. Balance: numeric only
            public static void ValidateBalance(string balance)
            {
                if (!double.TryParse(balance, out _))
                {
                    throw new Exception("Balance amount must be numeric only.");
                }
            }
        }
    }



