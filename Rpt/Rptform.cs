using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Belediyem
{
    public partial class Rptform : DevExpress.XtraEditors.XtraForm
    {
        string degisken, deger;
        public Rptform(string degiskenim,string degerim)
        {
            InitializeComponent();
            degisken = degiskenim;
            deger = degerim;
        }
        ReportDocument cryRpt = new ReportDocument();
        TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
        TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
        ConnectionInfo crConnectionInfo = new ConnectionInfo();
        Tables CrTables;      
        private void Rptform_Load(object sender, EventArgs e)
        {
            CrystalDecisions.Shared.ParameterDiscreteValue baslangicdeger = new
            CrystalDecisions.Shared.ParameterDiscreteValue();
            CrystalDecisions.Shared.ParameterValues baslangic = new
            CrystalDecisions.Shared.ParameterValues();

            if (degisken == "1")
            {
                string al = Application.StartupPath + "\\Rpt\\syardımliste.rpt";
                cryRpt.Load(al);

            }
            else if (degisken == "2")
            {
                string al = Application.StartupPath + "\\Rpt\\syardımdetayrpt.rpt";
                cryRpt.Load(al);
                baslangicdeger.Value = deger;
                baslangic.Add(baslangicdeger);
                cryRpt.DataDefinition.ParameterFields["id"].ApplyCurrentValues(baslangic);

            }
            else if (degisken == "3")
            {
                string al = Application.StartupPath + "\\Rpt\\vtlistesi.rpt";
                cryRpt.Load(al);

            }
            else if (degisken == "4")
            {
                string al = Application.StartupPath + "\\Rpt\\vtdetaylistesi.rpt";
                cryRpt.Load(al);
                baslangicdeger.Value = deger;
                baslangic.Add(baslangicdeger);
                cryRpt.DataDefinition.ParameterFields["id"].ApplyCurrentValues(baslangic);

            }
            CrTables = cryRpt.Database.Tables;
            foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            {
                crtableLogoninfo = CrTable.LogOnInfo;
                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                CrTable.ApplyLogOnInfo(crtableLogoninfo);
            }
            crystalReportViewer1.ReportSource = cryRpt;
            crystalReportViewer1.Refresh();
        }
    }
}