using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Services;

namespace SSMS.Pages.Admin
{
    public partial class ScanDevotee : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }   // Page_Load ends here

        [WebMethod]
        public static Dictionary<string, string> GetDevotee(string memberId)
        {
            int id;
            if (!int.TryParse(memberId, out id)) return null;

            DataTable dt = new SSMS.Masters.BL.BL().GetDevoteeByMemberId(id);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            var data = new Dictionary<string, string>();

            foreach (DataColumn column in dt.Columns)
            {
                object value = r[column];
                data[column.ColumnName] = value is DateTime
                    ? ((DateTime)value).ToString("dd-MM-yyyy")
                    : Convert.ToString(value);
            }

            return data;
        }
    }
}