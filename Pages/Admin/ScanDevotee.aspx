<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Admin/Admin_Master.Master" AutoEventWireup="true" CodeBehind="ScanDevotee.aspx.cs" Inherits="SSMS.Pages.Admin.ScanDevotee" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="text-center my-4">
    <h5>Scan ID card</h5>
    <input type="text" id="txtScan" class="form-control mx-auto" style="max-width:300px"
           placeholder="Scan barcode here" autocomplete="off" />
    <div id="scanMsg" class="text-danger mt-2"></div>
</div>

<div id="popup" style="display:none; position:fixed; inset:0; background:rgba(0,0,0,.5); z-index:2000">
    <div style="background:#fff; color:#111; width:90%; max-width:500px; max-height:80vh; overflow:auto; margin:10vh auto; padding:20px; border-radius:8px">
        <h5>Devotee Details</h5>
        <table class="table table-sm"><tbody id="details"></tbody></table>
        <div class="text-end">
            <button type="button" class="btn btn-secondary" onclick="closePopup();">Close</button>
        </div>
    </div>
</div>

<script type="text/javascript">
    var scanBox = document.getElementById('txtScan');
    scanBox.focus();

    scanBox.addEventListener('keydown', function (e) {
        if (e.key !== 'Enter') return;
        e.preventDefault(); // stops the page from posting back

        var id = scanBox.value.trim();
        scanBox.value = '';
        closePopup();
        if (id === '') return;

        fetch('<%= ResolveUrl("~/Pages/Admin/ScanDevotee.aspx/GetDevotee") %>', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
            body: JSON.stringify({ memberId: id })
        })
        .then(function (r) {
            if (!r.ok) throw new Error();
            return r.json();
        })
        .then(function (result) {
            if (!result.d) {
                document.getElementById('scanMsg').textContent = 'No devotee found for ' + id;
                return;
            }
            var body = document.getElementById('details');
            body.innerHTML = '';
            Object.keys(result.d).forEach(function (key) {
                var row = body.insertRow();
                row.insertCell().textContent = key;
                row.insertCell().textContent = result.d[key];
            });
            document.getElementById('popup').style.display = 'block';
        })
        .catch(function () {
            document.getElementById('scanMsg').textContent = 'Could not load details.';
        });
    });

    function closePopup() {
        document.getElementById('popup').style.display = 'none';
        document.getElementById('scanMsg').textContent = '';
        scanBox.focus();
    }
</script>
</asp:Content>
