using SSMS.Masters.GC;
using System;
using System.Text;
using ZXing;
using ZXing.OneD;

namespace SSMS.Pages.Admin
{
    public partial class IDAnnaprasad : System.Web.UI.Page
    {
        private readonly SSMS.Masters.BL.BL bl = new SSMS.Masters.BL.BL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // Open from a list page: IDAnnaprasad.aspx?SerialNo=123
            string serialNo = Request.QueryString["SerialNo"];
            if (!string.IsNullOrWhiteSpace(serialNo))
                ShowCard(bl.GetAnnaprasadIdCard(serialNo, null));
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            ShowCard(bl.GetAnnaprasadIdCard(null, txtRegisterNo.Text));
        }

        private void ShowCard(IDCardGC card)
        {
            lblMessage.Text = card == null
                ? "No Annaprasad record found. Check the number and try again."
                : "";

            // One sheet containing one card; null clears the previous card
            rptSheets.DataSource = card == null ? null : new[] { new[] { card } };
            rptSheets.DataBind();
        }

        protected string BarcodeSvg(object memberId)
        {
            string id = Convert.ToString(memberId).Trim();
            if (id == "") return "";

            // The matrix already has equal white margins on the left and right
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