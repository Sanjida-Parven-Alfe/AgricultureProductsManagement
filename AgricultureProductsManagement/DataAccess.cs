using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgricultureProductsManagement
{
    public class DataAccess
    {
        private SqlConnection sqlcon;

        public SqlConnection Sqlcon
        {
            get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;

        public SqlCommand Sqlcom
        {
            get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sqlda;

        public SqlDataAdapter Sqlda
        {
            get { return this.sqlda; }
            set { this.sqlda = value; }
        }

        private DataSet ds;

        public DataSet Ds 
        { 
            get { return this.ds; }
            set { this.ds = value; }
        }

        public DataAccess() 
        {
            this.Sqlcon = new SqlConnection(@"Data Source=DESKTOP-J8F243G;Initial Catalog=AgricultureProductManagement;Persist Security Info=True;User ID=sa;Password=18419901;TrustServerCertificate=True");
            Sqlcon.Open();
        }

        private void QueryText (string query) 
        {
            this.Sqlcom = new SqlCommand(query,this.Sqlcon);
        }

        public DataSet ExecuteQuery (string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon); 
            this.Sqlda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sqlda.Fill(this.Ds);
            return Ds;
        }

        public DataTable ExecuteQueryTable(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.sqlcon);
            this.Sqlda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sqlda.Fill(this.Ds);
            return Ds.Tables[0];
        }

        public int ExecuteDMLQuery(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            int u = this.Sqlcom.ExecuteNonQuery();
            return u;
        }
    }
}
