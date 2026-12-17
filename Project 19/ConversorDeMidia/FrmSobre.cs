using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TvPlayerVideoConverter
{
    public partial class FrmSobre : Form
    {
        public FrmSobre()
        {
            InitializeComponent();
            GetVersion();
        }

        private void GetVersion()
        {
            lblVersion.Text += ObterVersaoInstalada();
        }

        private string ObterVersaoInstalada()
        {
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                return ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
            }

            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);

            return fvi.FileVersion;
        }

        private void linkHandbrake_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkHandbrake.LinkVisited = true;
            System.Diagnostics.Process.Start(linkHandbrake.Text);
        }

        private void linkTvPlayer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkTvPlayer.LinkVisited = true;
            System.Diagnostics.Process.Start(linkTvPlayer.Text);
        }
    }
}
