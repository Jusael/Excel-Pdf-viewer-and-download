using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EBR_DOWNLOAD
{
    public partial class SelectServer : ExtendForm
    {
        public SelectServer()
        {
            InitializeComponent();

            btnSelectServer.Click += BtnSelectServer_Click;
        }

        private void BtnSelectServer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboSelectServer.EditValue.ToString() == "URS03")
                {
                   connectionString = @"Data Source= 172.30.101.19; Initial Catalog= GAMP_MES_SVR_URS03_TEST; User ID=sa ;Password=!Ats1928sw;";
                }
                else
                {
                    connectionString = @"Data Source= 172.30.101.19; Initial Catalog= GAMP_MES_20180209; User ID=sa ;Password=!Ats1928sw;";
                }
                
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
