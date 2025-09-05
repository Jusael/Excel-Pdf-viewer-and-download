using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EBR_DOWNLOAD
{
    public partial class ExecuteSql
    {

        private readonly string CONNECTION_STRING = "Server=127.00;Database=db;User Id=sa;Password=pw;";

        public DataTable SearchData(string kind , Dictionary<string, object> gd)
        {
            string sqlStr = string.Empty;
            string WhereParameter= string.Empty;

            switch(kind)
            {
                case "~":
                     sqlStr = @"
select ~
  from ~ a
 where ~ = @plant_cd
   and ~ = @item_cd
group by ~
";
                    break;

               

            }


            DataTable dt = ExecSql(sqlStr, gd);
            
            return dt;
        }
        

        public DataTable ExecSql(string sql, Dictionary<string, object> gd)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(CONNECTION_STRING))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    
                    foreach(KeyValuePair<string, object> item in gd)
                    {
                       SqlParameter param;

                        object objItem = item.Value.GetType();

                        switch (objItem)
                        { 
                            case int intType:
                                param = new SqlParameter("@" + item.Key.ToString(), SqlDbType.Int);
                                break;

                            case decimal decimalType:
                                param = new SqlParameter("@" + item.Key.ToString(), SqlDbType.Decimal);
                                break;

                            case long longType:
                                param = new SqlParameter("@" + item.Key.ToString(), SqlDbType.BigInt);
                                break;

                            default:
                                int itemLengh = item.Value.ToString().Length; 
                                param = new SqlParameter("@" + item.Key.ToString(), SqlDbType.NVarChar, itemLengh);
                                break;
                        }

                        param.Value = item.Value;

                        command.Parameters.Add(param);
                    }
                    
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                    
                }
            }

            return dataTable;
        }
    }
}
