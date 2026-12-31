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
            con = new SqlConnection ("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=JDB;Integrated Securitcmy=True;Encrypt=False");
            cmd = new SqlCommand();
            cmd.Connection = con;
            con.Close();
        }
        public bool InsertEmployee(int eid,string ename,int esal)
        {
            cmd.CommandText = $"insert into employee values({eid},'{ename}',{esal})";
            con.Open();
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res==1;
        }
    }
}
