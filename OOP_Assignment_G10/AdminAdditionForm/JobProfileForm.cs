using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10.AdminAdditionForm
{
    public partial class JobProfileForm : Form
    {
        private Job _job;
        private Repository repo = new Repository();
        public JobProfileForm(Job job)
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            _job = job;
            loadJobProfile();
        }

        private void loadJobProfile()
        {
            _job = repo.GetJob(_job.jobID);
            txtJobID.Text = _job.jobID.ToString();
            txtJobName.Text = _job.name;
            txtJobSalary.Text = "RM " + _job.startSalary + " - RM " + _job.endSalary;
            txtJobStatus.Text = _job.status;
            rtxJobQuantification.Text = _job.qualification;
            rtxJobTask.Text = _job.jobTask;
            if(_job.status == "Open")
            {
                btnChangeJobStatus.Text = "Close Job";
            } else if (_job.status == "Closed")
            {
                btnChangeJobStatus.Text = "Open Job";
            }
        }

        private void btnChangeJobStatus_Click(object sender, EventArgs e)
        {
            if(_job.status == "Open")
            {
                _job.status = "Closed";
                repo.UpdateJob(_job);
                loadJobProfile();
            }
            else
            {
                _job.status = "Open";
                repo.UpdateJob(_job);
                loadJobProfile();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
