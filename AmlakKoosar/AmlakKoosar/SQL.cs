using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmlakKoosar
{
    public static class SQL
    {
        public static string get_connection()
        {
            return "Data Source=localhost;" +
              "Initial Catalog=admin.login;" +
              "User id=sa;" +
              "Password=1383";
        }
    }
}
