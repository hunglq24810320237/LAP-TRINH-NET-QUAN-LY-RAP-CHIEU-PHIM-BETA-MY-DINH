using Microsoft.Reporting.WinForms;
using QuanLyRapChieuPhim.BUS;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmReport : Form
    {
        string movieID;
        DateTime FromDate;
        DateTime ToDate;
        public frmReport(string idMovie, DateTime fromDate, DateTime toDate)
        {
            InitializeComponent();
            GUI.UI.Theme.Apply(this);
            movieID = idMovie;
            FromDate = fromDate;
            ToDate = toDate;
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            LoadRevenue(movieID, FromDate, ToDate);
            this.rpViewer.RefreshReport();
        }

        void LoadRevenue(string idMovie, DateTime fromDate, DateTime toDate)
        {
            DataTable revenue = RevenueBUS.GetReportRevenue(idMovie, fromDate, toDate);

            this.rpViewer.LocalReport.ReportEmbeddedResource = "QuanLyRapChieuPhim.Reports.Report.rdlc";
            this.rpViewer.RefreshReport();

            ReportDataSource rds = new ReportDataSource();
            rds.Name = "DataSetRevenue";
            rds.Value = revenue;
            this.rpViewer.LocalReport.DataSources.Add(rds);

            //set parameter cho report
            ReportParameter[] reportParameter = new ReportParameter[2];
            reportParameter[0] = new ReportParameter("FromDate");
            reportParameter[0].Values.Add(FromDate.ToShortDateString());
            reportParameter[1] = new ReportParameter("ToDate");
            reportParameter[1].Values.Add(ToDate.ToShortDateString());

            this.rpViewer.LocalReport.SetParameters(reportParameter);
        }
    }
}
