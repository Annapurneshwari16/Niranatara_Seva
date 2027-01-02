using SSMS.Masters.GC;
using System;
using System.Collections.Generic;
using System.Text;
using ZXing;
using ZXing.OneD;

namespace SSMS.Pages.Admin
{
    public partial class IDAbhisheka : System.Web.UI.Page
    {
        private readonly SSMS.Masters.BL.BL bl = new SSMS.Masters.BL.BL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            string serialNo = Request.QueryString["SerialNo"];
            if (!string.IsNullOrWhiteSpace(serialNo))
                ShowCard(bl.GetAbhishekIdCard(serialNo, null));
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            ShowCard(bl.GetAbhishekIdCard(null, txtRegisterNo.Text));
        }

        private void ShowCard(IDCardGC card)
        {
            lblMessage.Text = card == null
                ? "No Abhishek record found. Check the number and try again."
                : "";

            // One sheet containing one card; null clears the previous card
            rptSheets.DataSource = card == null ? null : new[] { new[] { card } };
            rptSheets.DataBind();
        }

        protected string BarcodeSvg(object memberId)
        {
            string id = Convert.ToString(memberId).Trim();
            if (id == "") return "";

            var matrix = new Code128Writer().encode(id, BarcodeFormat.CODE_128, 0, 1);

            var svg = new StringBuilder();
            svg.AppendFormat(
                "<svg xmlns='http://www.w3.org/2000/svg' width='100%' height='50' viewBox='0 0 {0} 1' " +
                "preserveAspectRatio='none' shape-rendering='crispEdges' style='display:block; margin-top:4px'>",
                matrix.Width);

            for (int x = 0; x < matrix.Width; x++)
            {
                if (matrix[x, 0])
                    svg.AppendFormat("<rect x='{0}' y='0' width='1' height='1' fill='#000'/>", x);
            }

            svg.Append("</svg>");
            return svg.ToString();
        }
    }
}