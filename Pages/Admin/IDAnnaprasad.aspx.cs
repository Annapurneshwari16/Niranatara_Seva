using System;
using SSMS.Masters.GC;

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

            // A null card clears the previous devotee's details
            card = card ?? new IDCardGC();

            lblName.Text = Server.HtmlEncode(card.DevoteeName);
            lblAddress.Text = Server.HtmlEncode(card.FullAddress);
            lblRegisterNo.Text = Server.HtmlEncode(card.RegisterNo);
            lblSevaDate.Text = card.SevaDate.HasValue ? card.SevaDate.Value.ToString("dd-MM-yyyy") : "";
            lblIssueDate.Text = card.IssueDate.HasValue ? card.IssueDate.Value.ToString("dd-MM-yyyy") : "";
        }
    }
}