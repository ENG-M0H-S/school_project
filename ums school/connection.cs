using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ums_school
{
    class connection
    {
        public SqlConnection con;

        public connection()
        {
            con = new SqlConnection(@"Data Source=.;Database=School;Integrated Security=True");
            
        }
        
        public SqlConnection connect()
        {
            con.Open();
            return con;
        }

        public void disconnect()
        {
            if (con.State == ConnectionState.Open == true)
                con.Close();
        }
    }
}
