using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using SSMS.Masters.Helper;

// Aliases avoid clashes between namespace and class names (BL.BL, GC.*, System.GC)
using SevaBL = SSMS.Masters.BL.BL;
using SevaFilterGC = SSMS.Masters.GC.SevaFilterGC;

namespace SSMS.Pages.Admin
{
    public partial class Other_Sevas_List : System.Web.UI.Page
    {
        private readonly SevaBL bl = new SevaBL();
        private const string SevaType = "3";   // Other Sevas

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // ------------------------------------------------------------
        //  GRID BINDING
        // ------------------------------------------------------------
        private void BindGrid()
        {
            try
            {
                gvOtherSevas.DataSource = bl.GetSevaListAdvanced(SevaType, GetAllFilters());
                gvOtherSevas.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "fw-bold text-danger";
                lblMessage.Text = "❌ Error loading data: " + ex.Message;
            }
        }

        protected void ddlFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.TextMode = ddlFilterType.SelectedValue == "EntryDate"
                ? TextBoxMode.Date
                : TextBoxMode.SingleLine;

            txtFilterValue.Text = "";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlFilterType.SelectedIndex = 0;
            txtFilterValue.Text = "";
            txtFilterValue.TextMode = TextBoxMode.SingleLine;

            BindGrid();
        }

        protected void gvOtherSevas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvOtherSevas.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        // ------------------------------------------------------------
        //  ROW COMMANDS
        // ------------------------------------------------------------
        protected void gvOtherSevas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string serialNo = e.CommandArgument?.ToString();

            if (e.CommandName == "EditRow")
            {
                Response.Redirect("Add_Seva_Member_details.aspx?SerialNo=" + serialNo);
            }
            else if (e.CommandName == "DeleteRow")
            {
                if (Session["UserType"]?.ToString()?.ToLower() != "admin")
                {
                    lblMessage.Text = "❌ You are not authorized to delete.";
                    return;
                }

                DeleteRecord(serialNo);
                BindGrid();
            }
        }

        protected void gvOtherSevas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string userType = Session["UserType"]?.ToString()?.ToLower();
                LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");

                if (btnDelete != null && userType != "admin")
                {
                    btnDelete.Visible = false;
                }
            }
        }

        private void DeleteRecord(string serialNo)
        {
            try
            {
                int rowsAffected = bl.DeleteSeva(serialNo);

                // Log only if the record was actually deleted
                if (rowsAffected > 0)
                {
                    UserLogHelper.Log(
                        "DELETE",
                        "Other_Sevas_List.aspx",
                        serialNo,
                        serialNo,
                        "Other Seva Member record deleted");

                    lblMessage.CssClass = "fw-bold text-success";
                    lblMessage.Text = "✔ Record deleted successfully.";
                }
                else
                {
                    lblMessage.CssClass = "fw-bold text-danger";
                    lblMessage.Text = "❌ Record not found.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "fw-bold text-danger";
                lblMessage.Text = "❌ Error deleting record: " + ex.Message;
            }
        }

        // ------------------------------------------------------------
        //  ADVANCED SEARCH
        // ------------------------------------------------------------

        private DataTable SyncFiltersFromGrid()
        {
            DataTable dt = CreateFilterTable();

            for (int i = 0; i < gvAdvancedFilters.Rows.Count; i++)
            {
                GridViewRow row = gvAdvancedFilters.Rows[i];
                DropDownList ddlCondition = (DropDownList)row.FindControl("ddlCondition");
                DropDownList ddlColumn = (DropDownList)row.FindControl("ddlColumn");
                TextBox txtValue = (TextBox)row.FindControl("txtValue");

                DataRow dr = dt.NewRow();
                dr["Condition"] = (i == 0 || ddlCondition == null) ? "AND" : ddlCondition.SelectedValue;
                dr["Column"] = ddlColumn != null ? ddlColumn.SelectedValue : "SerialNo";
                dr["Value"] = txtValue != null ? txtValue.Text : "";
                dt.Rows.Add(dr);
            }

            ViewState["AdvancedFilters"] = dt;
            return dt;
        }

        private void BindFilterGrid(DataTable dt)
        {
            ViewState["AdvancedFilters"] = dt;
            gvAdvancedFilters.DataSource = dt;
            gvAdvancedFilters.DataBind();
        }

        private DataRow NewFilterRow(DataTable dt, string defaultCondition = "AND")
        {
            DataRow dr = dt.NewRow();
            dr["Condition"] = defaultCondition;
            dr["Column"] = "SerialNo";
            dr["Value"] = "";
            return dr;
        }

        protected void btnAdvancedSearch_Click(object sender, EventArgs e)
        {
            pnlAdvancedSearch.Visible = true;

            DataTable dt = SyncFiltersFromGrid();
            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(NewFilterRow(dt, "AND"));
                dt.Rows.Add(NewFilterRow(dt, "AND"));
            }
            else
            {
                dt.Rows.Add(NewFilterRow(dt, "AND"));
            }

            BindFilterGrid(dt);
        }
        protected void btnAddFilterRow_Click(object sender, EventArgs e)
        {
            pnlAdvancedSearch.Visible = true;
            DataTable dt = SyncFiltersFromGrid();
            dt.Rows.Add(NewFilterRow(dt, "AND"));
            BindFilterGrid(dt);
        }

        private List<SevaFilterGC> GetAllFilters()
        {
            var filters = new List<SevaFilterGC>();

            // 1. Normal Search at the top (if entered)
            if (!string.IsNullOrWhiteSpace(txtFilterValue.Text) && !string.IsNullOrWhiteSpace(ddlFilterType.SelectedValue))
            {
                filters.Add(new SevaFilterGC
                {
                    Condition = "AND",
                    Column = ddlFilterType.SelectedValue,
                    Value = txtFilterValue.Text.Trim()
                });
            }

            // 2. Advanced Search (if panel is visible)
            if (pnlAdvancedSearch.Visible)
            {
                foreach (var f in ReadAdvancedFilters())
                {
                    if (!string.IsNullOrWhiteSpace(f.Value))
                    {
                        filters.Add(f);
                    }
                }
            }

            return filters;
        }

        protected void btnApplyAdvancedSearch_Click(object sender, EventArgs e)
        {
            pnlAdvancedSearch.Visible = true;
            SyncFiltersFromGrid();

            var filters = GetAllFilters();
            if (filters.Count == 0)
            {
                lblMessage.CssClass = "fw-bold text-danger";
                lblMessage.Text = "⚠ Please enter a value to search.";
                return;
            }

            lblMessage.Text = "";
            AdvancedActive = true;
            gvOtherSevas.PageIndex = 0;
            BindGrid();
        }
        

        private List<SevaFilterGC> ReadAdvancedFilters()
        {
            var filters = new List<SevaFilterGC>();

            for (int i = 0; i < gvAdvancedFilters.Rows.Count; i++)
            {
                GridViewRow row = gvAdvancedFilters.Rows[i];
                DropDownList ddlCondition = (DropDownList)row.FindControl("ddlCondition");
                DropDownList ddlColumn = (DropDownList)row.FindControl("ddlColumn");
                TextBox txtValue = (TextBox)row.FindControl("txtValue");

                if (ddlColumn != null && txtValue != null)
                {
                    filters.Add(new SevaFilterGC
                    {
                        Condition = ddlCondition != null ? ddlCondition.SelectedValue : "AND",
                        Column = ddlColumn.SelectedValue,
                        Value = txtValue.Text
                    });
                }
            }

            return filters;
        }

        private bool AdvancedActive
        {
            get { return ViewState["AdvancedActive"] as bool? ?? false; }
            set { ViewState["AdvancedActive"] = value; }
        }
        protected void gvAdvancedFilters_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv == null) return;

            DropDownList ddlCondition = (DropDownList)e.Row.FindControl("ddlCondition");
            DropDownList ddlColumn = (DropDownList)e.Row.FindControl("ddlColumn");
            TextBox txtValue = (TextBox)e.Row.FindControl("txtValue");

            if (ddlCondition != null)
            {
                ddlCondition.Visible = true;
                if (drv["Condition"] != DBNull.Value && !string.IsNullOrEmpty(drv["Condition"].ToString()))
                {
                    ListItem c = ddlCondition.Items.FindByValue(drv["Condition"].ToString());
                    if (c != null) ddlCondition.SelectedValue = c.Value;
                }
            }

            if (ddlColumn != null && drv["Column"] != DBNull.Value)
            {
                ListItem col = ddlColumn.Items.FindByValue(drv["Column"].ToString());
                if (col != null) ddlColumn.SelectedValue = col.Value;
            }

            if (txtValue != null)
            {
                // Date column gets a date picker
                txtValue.TextMode = (ddlColumn != null && ddlColumn.SelectedValue == "EntryDate")
                    ? TextBoxMode.Date
                    : TextBoxMode.SingleLine;
                txtValue.Text = drv["Value"] != DBNull.Value ? drv["Value"].ToString() : "";
            }
        }
        protected void gvAdvancedFilters_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveFilter") return;

            GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

            DataTable dt = SyncFiltersFromGrid();

            if (row.RowIndex >= 0 && row.RowIndex < dt.Rows.Count)
                dt.Rows.RemoveAt(row.RowIndex);

            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(NewFilterRow(dt, "AND"));
                dt.Rows.Add(NewFilterRow(dt, "AND"));
            }

            BindFilterGrid(dt);
        }
        protected void btnClearAdvancedSearch_Click(object sender, EventArgs e)
        {
            ViewState["AdvancedFilters"] = null;

            gvAdvancedFilters.DataSource = null;
            gvAdvancedFilters.DataBind();

            pnlAdvancedSearch.Visible = false;

            BindGrid();
        }

        private DataTable CreateFilterTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Condition");
            dt.Columns.Add("Column");
            dt.Columns.Add("Value");
            return dt;
        }

        // ------------------------------------------------------------
        //  BULK DATE UPDATE
        // ------------------------------------------------------------
        protected void btnSetBulkDate_Click(object sender, EventArgs e)
        {
            DateTime selectedDate;

            if (string.IsNullOrEmpty(txtBulkDate.Text) ||
                !DateTime.TryParse(txtBulkDate.Text, out selectedDate))
            {
                lblMessage.Text = "⚠ Please select a date.";
                return;
            }

            // Collect checked rows (UI work)
            var serialNos = new List<string>();

            foreach (GridViewRow row in gvOtherSevas.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");

                if (chk != null && chk.Checked)
                {
                    serialNos.Add(gvOtherSevas.DataKeys[row.RowIndex].Value.ToString());
                }
            }

            try
            {
                int updatedCount = bl.UpdateEntryDate(serialNos, selectedDate);
                lblMessage.Text = $"✔ {updatedCount} records updated.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "❌ Error: " + ex.Message;
            }

            BindGrid();
        }
    }
}