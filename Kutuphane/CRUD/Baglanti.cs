using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane.CRUD
{
  public class Baglanti
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection("Server=.\\SQLEXPRESS;Database=KUTUPHANE_DB;Trusted_Connection=True;");
        }
    }
}
