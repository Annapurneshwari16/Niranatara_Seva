<%@ Page Title="Annaprasad ID Card" Language="C#" MasterPageFile="~/Pages/Admin/Admin_Master.Master" AutoEventWireup="true" CodeBehind="IDAnnaprasad.aspx.cs" Inherits="SSMS.Pages.Admin.IDAnnaprasad" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style id="cardStyle">
    @page { size: A4 portrait; margin: 0; }
    .sheet, .sheet * { box-sizing: border-box; margin: 0; padding: 0; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
    .sheet { font-family: 'Noto Sans Kannada', 'Nirmala UI', Arial, sans-serif; line-height: normal; }

    /* A4 sheet: 30px top and bottom, 5px left and right, 2 x 4 equal slots */
    .sheet { width: 794px; height: 1122px; margin: 0 auto 10px !important; padding: 30px 5px !important; background: #fff; overflow: hidden;
             display: grid; grid-template-columns: 390px 390px; grid-auto-rows: 262px; gap: 4px; align-content: start; }
    .slot { width: 390px; height: 262px; overflow: hidden; }

    /* Card is drawn at 892 x 600, then scaled to the slot */
    .idc { position: relative; width: 892px; height: 600px; zoom: 0.4372; background: #b4d6d3; color: #7d1f3c; font-weight: bold; }
    .idc div, .idc img { position: absolute; }
    .head { left: 16px; top: 10px; width: 860px; height: 182px; background: #f8ead6; border: 5px solid #8a4a24; }
    .head img { top: 14px; width: 122px; height: 136px; border-radius: 50%; }
    .line { left: 0; width: 850px; text-align: center; white-space: nowrap; }
    .navy { color: #252a55; }
    .sheet .box { padding: 0 12px !important; }
    .lab { left: 40px; width: 230px; font-size: 27px; white-space: nowrap; }
    .lab:after { content: ':'; position: absolute; right: 0; }
    .box { left: 286px; background: #fff; color: #111; font-size: 27px; padding: 0 12px; overflow: hidden; white-space: nowrap; }
    .short { width: 236px; }
    .sheet .box.bc { padding: 0 !important; }

</style>
<script src="https://cdn.jsdelivr.net/npm/jsbarcode@3.11.6/dist/JsBarcode.all.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-3">
        <div class="row justify-content-center d-print-none mb-3">
            <div class="col-12 col-lg-10 col-xl-8">
                <div class="input-group">
                    <asp:TextBox ID="txtRegisterNo" runat="server" CssClass="form-control" placeholder="Register No (e.g. D-001)" />
                    <asp:Button ID="btnShow" runat="server" Text="Show card" CssClass="btn btn-primary" OnClick="btnShow_Click" />
                    <button type="button" class="btn btn-outline-secondary" onclick="printCard();">Print card</button>
                </div>
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />
            </div>
        </div>

        <div id="printArea" class="overflow-auto">
    <asp:Repeater ID="rptSheets" runat="server">
        <ItemTemplate>
            <div class="sheet">
                <asp:Repeater runat="server" DataSource='<%# Container.DataItem %>'>
                    <ItemTemplate>
                        <div class="slot"><div class="idc">
                            <div class="head">
                                <img src='<%# ResolveUrl("~/assets/images/siddharrodha.png") %>' style="left:0px" alt="" />
                                <img src='<%# ResolveUrl("~/assets/images/gurunathswamij.png") %>' style="right:0px" alt="" />
                                <div class="line" style="top:2px; font-size:19px; color:#d6284b">॥ ಓಂ ನಮಃ ಶಿವಾಯ ॥</div>
                                <div class="line" style="top:32px; font-size:27px">ಶ್ರೀ ಸಿದ್ಧಾರೂಢ ಸ್ವಾಮಿಯವರ ಮಠ ಟ್ರಸ್ಟ್ ಕಮೀಟಿ, ಹುಬ್ಬಳ್ಳಿ.</div>
                                <div class="line navy" style="top:76px; font-size:19px">SHRI SIDDHAROODHA SWAMIJI MATH TRUST COMMITTEE, HUBBALLI</div>
                                <div class="line navy" style="top:108px; font-size:18px">Hubli 580 024. Dist. Dharwad (Karnataka) Telefax. 0836-2203485.</div>
                                <div class="line navy" style="top:136px; font-size:17px">e-mail: ssmath1836@gmail.com websit : www.srisiddharoodhaswamiji.in</div>
                            </div>

                            <div style="left:0; width:892px; top:200px; text-align:center; font-size:27px; color:#d6284b">☙ ನಿರಂತರ ದಾಸೋಹ / ಸೇವಾ ಗುರುತಿನ ಪತ್ರ ❧</div>

                            <div class="lab" style="top:260px">ಹೆಸರು</div>
                            <div class="box" style="top:246px; width:600px; height:58px; line-height:58px; text-overflow:ellipsis"><%#: Eval("DevoteeName") %></div>

                            <div class="lab" style="top: 356px">ವಿಳಾಸ</div>
                            <div class="box" style="top: 308px; width: 600px; height: 96px; line-height: 32px; white-space: normal"><%#: Eval("FullAddress") %></div>

                            <div class="lab" style="top: 426px">ಸೇವೆಯ ದಿನಾಂಕ</div>
                            <div class="box short" style="top: 408px; height: 56px; line-height: 56px"><%#: Eval("SevaDate", "{0:dd-MM-yyyy}") %></div>

                            <div class="lab" style="top: 482px">ನೋಂದಣಿ ಸಂಖ್ಯೆ</div>
                            <div class="box short" style="top: 468px; height: 54px; line-height: 54px"><%#: Eval("RegisterNo") %></div>
                            <!-- MemberID barcode -->
                            <div class="lab" style="top: 538px">ಬಾರ್‌ಕೋಡ್</div>
                            <div class="box short bc" style="top: 526px; height: 58px"><%# BarcodeSvg(Eval("MemberID")) %></div>

                            <%-- <div class="lab" style="top:538px">ದಿನಾಂಕ</div>
                            <div class="box short" style="top:526px; height:54px; line-height:54px"><%#: Eval("IssueDate", "{0:dd-MM-yyyy}") %></div>--%>

                            <!-- Sd and chairman signature block -->
                            <div style="left: 536px; width: 346px; top: 440px; text-align: center; font-size: 21px; line-height: 34px">
                                -Sd-<br />
                                ಚೇರಮನ್ಯರ್<br />
                                ಶ್ರೀ ಸಿದ್ಧಾರೂಢ ಸ್ವಾಮಿಯವರ ಮಠ<br />
                                ಟ್ರಸ್ಟ್ ಕಮೀಟಿ, ಹುಬ್ಬಳ್ಳಿ
                            </div>

                            <!-- Seal: must come after the text so it stamps over it -->
                            <img src='<%# ResolveUrl("~/assets/images/Seal3.png") %>' alt=""
                                style="left: 742px; top: 415px; width: 130px; height: 130px; mix-blend-mode: multiply" />

                            <div style="left: 0; top: 588px; width: 892px; height: 5px; background: #fff"></div>
                        </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
    </div>

    <script type="text/javascript">
        function printCard() {
            var area = document.getElementById('printArea');
            if (!area.querySelector('.sheet')) { alert('Show a card first.'); return; }

            var w = window.open('', '_blank', 'width=900,height=700');
            if (!w) { alert('Please allow pop-ups for this site to print the card.'); return; }

            w.document.write(
                '<!DOCTYPE html><html><head><meta charset="utf-8"><title>ID Card</title>' +
                '<base href="' + location.href + '">' +
                '<style>' + document.getElementById('cardStyle').innerHTML +
                'body { margin: 0; } .sheet { margin: 0 auto !important; }' +
                '</style></head>' +
                '<body onload="window.focus(); window.print();">' +
                area.innerHTML +
                '</body></html>');
            w.document.close();
        }
</script>
</asp:Content>
