using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EBR_DOWNLOAD
{
    public partial class ExtendForm : Form
    {
        public ExecuteSql exeCuteSql = new ExecuteSql();
        
        public readonly string PLANT_CD = "1000";

        public string connectionString = string.Empty;
        
        public enum MBR_STATUSTABLE
        {
            ORIGINTABLE = 0,
            AUDITTABLE = 1,
        }

        public enum EBR_STATUSTABLE
        {
            ORIGINTABLE = 0,
            AUDITTABLE = 1,
        }
    }
}
