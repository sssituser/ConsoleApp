using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
namespace ConsoleAppFrontEnd
{
    internal class BusinessLogic
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader dr;
        DataTable dt;
        public BusinessLogic ()
        {
            con = new SqlConnection ();
            cmd = new SqlCommand();
            cmd.Connection = con;
            con.Close ();
        }
    }
}
