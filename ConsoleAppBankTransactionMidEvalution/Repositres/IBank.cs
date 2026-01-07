using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankTransactionMidEvalution.Repositres
{
    public interface IBank
    {// puting all method for the crud Operations it is not implemented(interface)

        //  1.Adding the customer
        void AddCustomer();

        // 2.Update customer details
        void UpdateCustomer();

        // 3.deleting customer 

        void DeleteCustomer( int AccountNumber);

        // 4.listing all the customer

        void ListCustomer();

        // 5.List specfic customer

        void GetSpecificCustomer( int AccountNumber);





       


    }
}
