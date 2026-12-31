using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank.Infrastructure.Data
{
    public class DbConnectionFactory
    {
        private  string _connectionSrting;

        public DbConnectionFactory()
        {
            _connectionSrting = @"Data Source=(localdb)\v11.0;Initial Catalog=BankManagementDB;Integrated Security=True;";
        }
        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionSrting);

        }
    }



    
}
