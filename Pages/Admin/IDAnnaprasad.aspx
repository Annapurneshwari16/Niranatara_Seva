<%@ Page Title="Annaprasad ID Card" Language="C#" MasterPageFile="~/Pages/Admin/Admin_Master.Master" AutoEventWireup="true" CodeBehind="IDAnnaprasad.aspx.cs" Inherits="SSMS.Pages.Admin.IDAnnaprasad" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 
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

        <div class="row justify-content-center">
            <div class="col-12 col-lg-10 col-xl-8">
                <div id="idCard" class="bg-info-subtle text-danger-emphasis border border-info-subtle p-2">

                    <!-- Header -->
                    <div class="bg-warning-subtle border border-4 border-danger-emphasis p-1">
                        <div class="row g-1 align-items-center text-center">
                            <div class="col-2">
                                <asp:Image ID="imgLeft" runat="server" ImageUrl="~/assets/images/siddharrodha.png" CssClass="img-fluid rounded-circle" AlternateText="Swamiji" />
                            </div>
                            <div class="col-8">
                                <div class="small fw-bold text-danger">॥ ಓಂ ನಮಃ ಶಿವಾಯ ॥</div>
                                <div class="fs-6 fw-bold lh-sm">ಶ್ರೀ ಸಿದ್ಧಾರೂಢ ಸ್ವಾಮಿಯವರ ಮಠ ಟ್ರಸ್ಟ್ ಕಮೀಟಿ, ಹುಬ್ಬಳ್ಳಿ.</div>
                                <div class="small fw-bold text-primary-emphasis">SHRI SIDDHAROODHA SWAMIJI MATH TRUST COMMITTEE, HUBBALLI</div>
                                <div class="small text-primary-emphasis lh-sm">Hubli 580 024. Dist. Dharwad (Karnataka) Telefax. 0836-2203485.</div>
                                <div class="small text-primary-emphasis lh-sm text-break">e-mail: ssmath1836@gmail.com websit : www.srisiddharoodhaswamiji.in</div>
                            </div>
                            <div class="col-2">
                                <asp:Image ID="imgRight" runat="server" ImageUrl="~/assets/images/gurunathswamij.png" CssClass="img-fluid rounded-circle" AlternateText="Swamiji" />
                            </div>
                        </div>
                    </div>

                    <div class="text-center text-danger fw-bold fs-5 py-2">☙ ನಿರಂತರ ದಾಸೋಹ / ಸೇವಾ ಗುರುತಿನ ಪತ್ರ ❧</div>

                    <!-- Name -->
                    <div class="row g-1 fw-bold fs-5 mb-1">
                        <div class="col-4 d-flex justify-content-between align-items-center px-2"><span>ಹೆಸರು</span><span>:</span></div>
                        <div class="col-8">
                            <div class="bg-white text-dark h-100 px-2 py-2"><asp:Label ID="lblName" runat="server" />&nbsp;</div>
                        </div>
                    </div>

                    <!-- Address -->
                    <div class="row g-1 fw-bold fs-5 mb-1">
                        <div class="col-4 d-flex justify-content-between align-items-end px-2 pb-3"><span>ವಿಳಾಸ</span><span>:</span></div>
                        <div class="col-8">
                            <div class="bg-white text-dark h-100 px-2 py-4"><asp:Label ID="lblAddress" runat="server" />&nbsp;</div>
                        </div>
                    </div>

                    <!-- Dates, register number and signature -->
                    <div class="row g-1 fw-bold fs-5">
                        <div class="col-8">
                            <div class="row g-1 mb-1">
                                <div class="col-6 d-flex justify-content-between align-items-end px-2"><span class="text-nowrap">ಸೇವೆಯ ದಿನಾಂಕ</span><span>:</span></div>
                                <div class="col-6"><div class="bg-white text-dark h-100 px-2 py-3"><asp:Label ID="lblSevaDate" runat="server" />&nbsp;</div></div>
                            </div>
                            <div class="row g-1 mb-1">
                                <div class="col-6 d-flex justify-content-between align-items-center px-2"><span class="text-nowrap">ನೋಂದಣಿ ಸಂಖ್ಯೆ</span><span>:</span></div>
                                <div class="col-6"><div class="bg-white text-dark h-100 px-2 py-2"><asp:Label ID="lblRegisterNo" runat="server" />&nbsp;</div></div>
                            </div>
                            <div class="row g-1">
                                <div class="col-6 d-flex justify-content-between align-items-center px-2"><span>ದಿನಾಂಕ</span><span>:</span></div>
                                <div class="col-6"><div class="bg-white text-dark h-100 px-2 py-2"><asp:Label ID="lblIssueDate" runat="server" />&nbsp;</div></div>
                            </div>
                        </div>
                        <div class="col-4 align-self-end text-center fs-6 lh-lg">
                            ಚೇರಮನ್ಯರ್<br />
                            ಶ್ರೀ ಸಿದ್ಧಾರೂಢ ಸ್ವಾಮಿಯವರ ಮಠ<br />
                            ಟ್ರಸ್ಟ್ ಕಮೀಟಿ, ಹುಬ್ಬಳ್ಳಿ
                        </div>
                    </div>

                    <hr class="border border-2 border-white opacity-100 mt-4 mb-2" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function printCard() {
            var w = window.open('', '_blank', 'width=800,height=700');
            if (!w) { alert('Please allow pop-ups for this site to print the card.'); return; }

            w.document.write(
                '<!DOCTYPE html><html><head><meta charset="utf-8"><title>ID Card</title>' +
                '<base href="' + location.href + '">' +
                '<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">' +
                '</head><body class="p-2" style="-webkit-print-color-adjust:exact; print-color-adjust:exact;" ' +
                'onload="window.focus(); window.print();">' +
                document.getElementById('idCard').outerHTML +
                '</body></html>');
            w.document.close();
        }
    </script>
</asp:Content>
