using Irony;
using SSMS.Masters.GC;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using ZXing;
using ZXing.OneD;

namespace SSMS.Pages.Admin
{
    public partial class IDAnnaprasadPrint : System.Web.UI.Page
    {
        private const int CardsPerSheet = 8;
        private readonly SSMS.Masters.BL.BL bl = new SSMS.Masters.BL.BL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var serialNos = Session["IDCardSerials"] as List<string>;
            if (serialNos == null || serialNos.Count == 0)
            {
                lblMessage.Text = "No members selected. Go back to the list and select members.";
                return;
            }

            List<IDCardGC> cards = bl.GetAnnaprasadIdCards(serialNos);
            var sheets = new List<List<IDCardGC>>();

            for (int i = 0; i < cards.Count; i += CardsPerSheet)
                sheets.Add(cards.GetRange(i, Math.Min(CardsPerSheet, cards.Count - i)));

            rptSheets.DataSource = sheets;
            rptSheets.DataBind();
        }
        // Returns the MemberID as a Code 128 barcode (inline SVG) with the ID below it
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