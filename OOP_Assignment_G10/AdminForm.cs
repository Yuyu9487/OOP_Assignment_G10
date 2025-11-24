using Microsoft.VisualBasic;
using OOP_Assignment_G10.AdminAdditionForm;
using OOP_Assignment_G10.AdminInputForm;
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
using System.Windows.Forms.DataVisualization.Charting;

namespace OOP_Assignment_G10
{
    public partial class AdminForm : Form
    {
        public static string[] userRoles = new string[] { null, "Student", "Supervisor", "HR", "Admin"};

        // store current user that login
        private User _user;
        // store all panels for switching
        private Panel[] panels;
        // create repository object to access database
        private Repository repo = new Repository();
        // used to filter user by role in user management panel
        private int currentRoleIndex = 0;
        // store companies by company ID for job and application management panel
        Dictionary<int, Company> _companies = new Dictionary<int, Company>();
        public AdminForm(User user)
        {
            InitializeComponent();
            // initialize attributes
            panels = new Panel[]{ panelProfile, panelUser, panelCompany, panelJob, panelApplication, panelReport };
            this._user = user;
            cmbUserRole.SelectedIndex = 0;
            // Apply UI hover effects in this form
            HoverEffect.Apply(this);
        }

        // Main Admin Menu

        // Switch panels by index
        private void switchPanel(int index)
        {
            for(int i = 0; i < panels.Length; i++)
            {
                if (index == i) panels[i].Show();
                else panels[i].Hide();
            }
        }

        // Hide and Open Menu
        private void btnHideMenu_Click(object sender, EventArgs e)
        {
            panelMenu.Visible = false;
            foreach (Panel panel in panels)
            {
                panel.Left = panelMenu.Left + 14;
            }
        }

        private void btnOpenMenu_Click(object sender, EventArgs e)
        {
            panelMenu.Visible = true;
            foreach(Panel panel in panels)
            {
                panel.Left = panelMenu.Right;
            }
        }

        private void btnOpenProfile_Click(object sender, EventArgs e)
        {
            switchPanel(0);
            setUp_profile();
        }

        private void btnOpenUserPanel_Click(object sender, EventArgs e)
        {
            switchPanel(1);
            displayUser_dgvUsers();
        }

        private void btnOpenCompanyPanel_Click(object sender, EventArgs e)
        {
            switchPanel(2);
            load_cmbCompanyLocation();
            displayCompany_dgvCompanies();
        }

        private void btnOpenJobPanel_Click(object sender, EventArgs e)
        {
            switchPanel(3);
            load_cmbJobCompany();
            displayJob_dgvJobs();
        }

        private void btnOpenApplicationPanel_Click(object sender, EventArgs e)
        {
            switchPanel(4);
            load_cmbApplicationCompany();
            displayApplication_dgvApplication();
        }

        private void btnOpenReportPanel_Click(object sender, EventArgs e)
        {
            switchPanel(5);
            loadChart();
        }

        // Exit to home form
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            HomeForm homeForm = new HomeForm();
            homeForm.Show();
        }

        // Profile
        private void setUp_profile()
        {
            txtProfileName.Text = _user.name;
            txtProfileEmail.Text = _user.email;
            txtProfileContact.Text = _user.contact;
        }

        // Edit and save profile
        private void btnProfileEdit_Click(object sender, EventArgs e)
        {
            if(btnProfileEdit.Text == "Edit")
            {
                txtProfileName.ReadOnly = false;
                txtProfileEmail.ReadOnly = false;
                txtProfileContact.ReadOnly = false;
                btnProfileEdit.Text = "Save";
            }
            else
            {
                string name = txtProfileName.Text.Trim();
                string email = txtProfileEmail.Text.Trim();
                string contact = txtProfileContact.Text.Trim();
                txtProfileName.ReadOnly = true;
                txtProfileEmail.ReadOnly = true;
                txtProfileContact.ReadOnly = true;
                btnProfileEdit.Text = "Edit";
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Please Enter your profile detail.");
                    return;
                }
                else if (!repo.checkEmail(email, _user.userID)) return;
                User user = new User()
                {
                    userID = _user.userID,
                    name = name,
                    email = email,
                    contact = contact
                };
                repo.UpdateUser(user);
                _user = repo.GetUser(_user.userID);
            }
        }

        // Change password using input box
        private void btnProfileChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Your Password", null).Trim();
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }
            repo.UpdateUserPassword(_user.userID, password);
            _user = repo.GetUser(_user.userID);
        }

        // User Management

        // display filtered users in data grid view
        private void displayUser_dgvUsers()
        {
            string userNameFilter = txtUserNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(userNameFilter)) userNameFilter = "";

            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Role");
            datatable.Columns.Add("Contact");
            datatable.Columns.Add("Email");

            List<User> users = repo.GetUsers(userNameFilter, userRoles[currentRoleIndex]);

            foreach (User user in users)
            {
                DataRow row = datatable.NewRow();
                row["ID"] = user.userID;
                row["Name"] = user.name;
                row["Email"] = user.email;
                row["Contact"] = user.contact;
                row["Role"] = user.role;

                datatable.Rows.Add(row);
            }
            dgvUsers.DataSource = datatable;
        }

        // delete selected user
        private void btn_DeleteUser_Click(object sender, EventArgs e)
        {
            //find the selected user ID from the datagridview
            if (dgvUsers.SelectedRows != null && dgvUsers.SelectedRows.Count > 0)
            {
                int userID = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells[0].Value);
                string name = dgvUsers.SelectedRows[0].Cells[1].Value.ToString();
                DialogResult confirmDelete = MessageBox.Show($"Do you want to delete user '{name}'?", "Confirm Delete User", MessageBoxButtons.OKCancel);
                // if confirm, delete the user from database
                if (confirmDelete == DialogResult.OK)
                {
                    repo.DeleteUser(userID);
                    displayUser_dgvUsers();
                }
            }
        }

        // set current role index and display users
        private void cmbUserRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentRoleIndex = cmbUserRole.SelectedIndex;
            displayUser_dgvUsers();
        }

        // display users
        private void btnUserSearch_Click(object sender, EventArgs e)
        {
            displayUser_dgvUsers();
        }

        // open create user form
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            CreateUserForm createUserForm = new CreateUserForm();
            createUserForm.ShowDialog();
            displayUser_dgvUsers();
        }

        // edit selected user
        private void btnUserList_EditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows == null || dgvUsers.SelectedRows.Count < 1) return;
            int userID = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells[0].Value);
            // open different profile form base on user role
            switch (dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString())
            {
                case "Student":
                    Student student = repo.GetStudent(userID);
                    if (student != null)
                    {
                        StudentProfileForm studentProfileForm = new StudentProfileForm(student);
                        studentProfileForm.Show();
                    }
                    break;
                case "Supervisor":
                    Supervisor supervisor = repo.GetSupervisorWithUserID(userID);
                    if (supervisor != null)
                    {
                        SupervisorProfileForm supervisorProfileForm = new SupervisorProfileForm(supervisor);
                        supervisorProfileForm.Show();
                    }
                    break;
                case "HR":
                    HumanResource humanResource = repo.GetHumanResource(userID);
                    if(humanResource != null)
                    {
                        HRProfileForm hRProfileForm = new HRProfileForm(humanResource);
                        hRProfileForm.Show();
                    }
                    break;
                case "Admin":
                    User admin = repo.GetUser(userID);
                    if (admin != null)
                    {
                        AdminProfileForm adminProfileForm = new AdminProfileForm(admin);
                        adminProfileForm.Show();
                    }
                    break;
                default:
                    break;
            }
        }

        // company management

        // load company locations into comboBox
        private void load_cmbCompanyLocation()
        {
            cmbCompanyLocation.Items.Clear();
            cmbCompanyLocation.Items.Add("All");
            List<Company> companies = repo.GetCompanies();
            foreach (Company company in companies)
            {
                if (!cmbCompanyLocation.Items.Contains(company.location))
                    cmbCompanyLocation.Items.Add(company.location);
            }
        }

        // display filtered companies in data grid view
        private void displayCompany_dgvCompanies()
        {
            List<Company> companies;
            string companyNameFilter = txtCompanyNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(companyNameFilter)) companyNameFilter = "";

            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Location");

            if(cmbCompanyLocation.SelectedIndex < 1) companies = repo.GetCompanies(companyNameFilter);
            else companies = repo.GetCompanies(companyNameFilter, cmbCompanyLocation.SelectedItem.ToString());

            foreach (Company company in companies)
            {
                var row = datatable.NewRow();
                row["ID"] = company.companyID;
                row["Name"] = company.name;
                row["Location"] = company.location;

                datatable.Rows.Add(row);
            }
            dgvCompanies.DataSource = datatable;
        }

        // display companies
        private void btnCompanySearch_Click(object sender, EventArgs e)
        {
            displayCompany_dgvCompanies();
        }

        // edit selected company
        private void btnEditCompany_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.SelectedRows == null || dgvCompanies.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a company.");
                return;
            }
            int companyID = Convert.ToInt32(dgvCompanies.SelectedRows[0].Cells[0].Value);
            Company company = repo.GetCompany(companyID);
            if (company == null) return;
            CompanyProfileForm companyProfileForm = new CompanyProfileForm(company);
            companyProfileForm.Show();
        }

        // create new company
        private void btnAddCompany_Click(object sender, EventArgs e)
        {
            CreateCompanyForm createCompanyForm = new CreateCompanyForm();
            createCompanyForm.ShowDialog();
            displayCompany_dgvCompanies();
        }

        // display companies
        private void cmbCompanyLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            displayCompany_dgvCompanies();
        }

        // delete selected company
        private void btnDeleteCompany_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.SelectedRows != null && dgvCompanies.SelectedRows.Count > 0)
            {
                int companyID = Convert.ToInt32(dgvCompanies.SelectedRows[0].Cells[0].Value);
                string name = dgvCompanies.SelectedRows[0].Cells[1].Value.ToString();
                DialogResult confirmDelete = MessageBox.Show($"Do you want to delete company '{name}'?", "Confirm Delete Company", MessageBoxButtons.OKCancel);
                if (confirmDelete == DialogResult.OK)
                {
                    repo.DeleteCompany(companyID);
                    displayCompany_dgvCompanies();
                }
            }
        }

        // job management

        // load companies into comboBox
        private void load_cmbJobCompany()
        {
            cmbJobCompany.Items.Clear();
            cmbJobCompany.Items.Add("All");
            List<Company> companies = repo.GetCompanies();
            // reset company dictionary
            _companies.Clear();
            foreach (Company company in companies)
            {
                // add company to dictionary and comboBox
                _companies.Add(company.companyID, company);
                cmbJobCompany.Items.Add(company.name);
            }
        }

        // display filtered jobs in data grid view
        private void displayJob_dgvJobs()
        {
            List<Job> jobs;
            string name = txtJobName.Text;
            if (string.IsNullOrEmpty(name)) name = "";
            if (cmbJobCompany.SelectedIndex > 0)
            {
                // use FirstOrDefault to compare Pair.Value.name(company name) and Selected company name, find the company id in dictionary
                jobs = repo.GetJobs(name, _companies.FirstOrDefault(pair => pair.Value.name == cmbJobCompany.SelectedItem.ToString()).Key);
            }
            else
            {
                jobs = repo.GetJobs(name);
            }

            DataTable datatable = new DataTable();
            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Company");
            datatable.Columns.Add("Status");
            datatable.Columns.Add("Qualification");
            datatable.Columns.Add("Start Salary");
            datatable.Columns.Add("End Salary");

            foreach (Job job in jobs)
            {
                var row = datatable.NewRow();
                row["ID"] = job.jobID;
                row["Name"] = job.name;
                row["Status"] = job.status;
                row["Qualification"] = job.qualification;
                row["Start Salary"] = job.startSalary;
                row["End Salary"] = job.endSalary;
                row["Company"] = _companies[job.companyID].name;

                datatable.Rows.Add(row);
            }
            dgvJobs.DataSource = datatable;
        }

        // dispaly jobs
        private void cmbJobCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            displayJob_dgvJobs();
        }

        // display jobs
        private void btnSearchJob_Click(object sender, EventArgs e)
        {
            displayJob_dgvJobs();
        }

        // edit selected job
        private void btnEditJob_Click(object sender, EventArgs e)
        {
            if (dgvJobs.SelectedRows == null || dgvJobs.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a job.");
                return;
            }
            int jobID = Convert.ToInt32(dgvJobs.SelectedRows[0].Cells[0].Value);
            Job job = repo.GetJob(jobID);
            JobProfileForm jobProfileForm = new JobProfileForm(job);
            jobProfileForm.Show();
        }

        // delete selected job
        private void btnDeleteJob_Click(object sender, EventArgs e)
        {
            if (dgvJobs.SelectedRows != null && dgvJobs.SelectedRows.Count > 0)
            {
                int jobID = Convert.ToInt32(dgvJobs.SelectedRows[0].Cells[0].Value);
                string name = dgvJobs.SelectedRows[0].Cells[1].Value.ToString();
                DialogResult confirmDelete = MessageBox.Show($"Do you want to delete job '{name}'?", "Confirm Delete Job", MessageBoxButtons.OKCancel);
                if (confirmDelete == DialogResult.OK)
                {
                    repo.DeleteJob(jobID);
                    displayJob_dgvJobs();
                }
            }
        }

        // application management

        // load companies into comnboBox
        private void load_cmbApplicationCompany()
        {
            cmbApplicationCompany.Items.Clear();
            cmbApplicationCompany.Items.Add("All");
            List<Company> companies = repo.GetCompanies();
            // reset company dictionary
            _companies.Clear();
            foreach (Company company in companies)
            {
                // add company to dictionary and comboBox
                _companies.Add(company.companyID, company);
                cmbApplicationCompany.Items.Add(company.name);
            }
        }

        // display filtered applications in data grid view
        private void displayApplication_dgvApplication()
        {
            List<ApplicationForm> applications;
            string Jobname = txtApplicationJobName.Text;
            if (string.IsNullOrEmpty(Jobname)) Jobname = "";
            if (cmbApplicationCompany.SelectedIndex > 0)
            {
                // use FirstOrDefault to compare Pair.Value.name(company name) and Selected company name, find the company id in dictionary
                applications = repo.GetApplications(Jobname, _companies.FirstOrDefault(pair => pair.Value.name == cmbApplicationCompany.SelectedItem.ToString()).Key);
            }
            else
            {
                applications = repo.GetApplications(Jobname);
            }

            DataTable datatable = new DataTable();
            datatable.Columns.Add("ID");
            datatable.Columns.Add("Job ID");
            datatable.Columns.Add("Job Name");
            datatable.Columns.Add("Company Name");
            datatable.Columns.Add("Student ID");
            datatable.Columns.Add("Student Name");
            datatable.Columns.Add("Status");
            datatable.Columns.Add("Response");
            datatable.Columns.Add("Salary");
            datatable.Columns.Add("Start Date");
            datatable.Columns.Add("Duration");
            datatable.Columns.Add("Details");

            foreach (ApplicationForm application in applications)
            {
                var row = datatable.NewRow();
                row["ID"] = application.applicationID;
                row["Job ID"] = application.jobID;
                Job job = repo.GetJob(application.jobID);
                row["Job Name"] = job.name;
                row["Company Name"] = _companies[job.companyID].name;
                row["Student ID"] = application.studentID;
                Student student = repo.GetStudentWithStudentID(application.studentID);
                User user = repo.GetUser(student.userID);
                row["Student Name"] = user.name;
                row["Status"] = application.status;
                row["Response"] = application.userResponse;
                row["Salary"] = "RM " + application.salary;
                row["Start Date"] = application.startDate.ToString("dd/MM/yyyy");
                row["Duration"] = application.duration;
                row["Details"] = application.details;

                datatable.Rows.Add(row);
            }
            dgvApplications.DataSource = datatable;
        }

        // display applications
        private void btnSearchApplication_Click(object sender, EventArgs e)
        {
            displayApplication_dgvApplication();
        }

        // display applications
        private void cmbApplicationCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            displayApplication_dgvApplication();
        }

        // delete selected applications
        private void btnDeleteApplication_Click(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows != null && dgvApplications.SelectedRows.Count > 0)
            {
                int applicationID = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells[0].Value);
                string name = dgvApplications.SelectedRows[0].Cells[2].Value.ToString();
                DialogResult confirmDelete = MessageBox.Show($"Do you want to delete application for job '{name}'?", "Confirm Delete Application", MessageBoxButtons.OKCancel);
                if (confirmDelete == DialogResult.OK)
                {
                    repo.DeleteApplication(applicationID);
                    displayApplication_dgvApplication();
                }
            }
        }

        // report

        // load data into charts
        private void loadChart()
        {
            List<Student> students = repo.GetStudents();
            List<Company> companies = repo.GetCompanies();
            List<Job> jobs = repo.GetJobs();
            List<string> jobNames = new List<string>();

            foreach (Job job in jobs)
            {
                if (!jobNames.Contains(job.name)) jobNames.Add(job.name);
            }

            loadStudentSeries(students);
            loadCompanySeries(companies, jobs, jobNames);
            loadJobSeries(jobNames);
            loadApplicationSeries();
        }

        // load chart of students data
        private void loadStudentSeries(List<Student> students)
        {
            chartStudent.ChartAreas.Clear();
            chartStudent.Legends.Clear();
            chartStudent.Series.Clear();
            chartStudent.Titles.Clear();

            int studentsNum = students.Count;
            int hasJob = 0, noJob = 0;

            Series seriesStudent = new Series("Student");
            seriesStudent.ChartType = SeriesChartType.Column;
            seriesStudent.YValueType = ChartValueType.Int32;

            foreach (Student student in students)
            {
                if (student.jobID == 0) noJob++;
                else hasJob++;
            }

            // Add data points to the series
            seriesStudent.Points.AddXY("Total", studentsNum);
            chartStudent.Legends.Add("Total");
            seriesStudent.Points.AddXY("Has Job", hasJob);
            chartStudent.Legends.Add("Has Job");
            seriesStudent.Points.AddXY("No Job", noJob);
            chartStudent.Legends.Add("No Job");

            // Add the series to the chart
            chartStudent.ChartAreas.Add(new ChartArea("Students"));
            chartStudent.Series.Add(seriesStudent);
            chartStudent.Titles.Add("Student");
            chartStudent.ChartAreas[0].AxisX.Title = "Students Type";
            chartStudent.ChartAreas[0].AxisY.Title = "Number";
        }

        // load chart of Company
        private void loadCompanySeries(List<Company> companies, List<Job> jobs, List<string> jobNames)
        {
            chartCompany.ChartAreas.Clear();
            chartCompany.Legends.Clear();
            chartCompany.Series.Clear();
            chartCompany.Titles.Clear();

            int companiesNum = companies.Count;
            chartCompany.ChartAreas.Add(new ChartArea("Company Job"));
            chartCompany.ChartAreas.Add(new ChartArea("Company Student"));

            // Initialize Series of Company Job
            Series[] seriesCompanyJobs = new Series[jobNames.Count];
            for (int jNum = 0; jNum < jobNames.Count; jNum++)
            {
                seriesCompanyJobs[jNum] = new Series(jobNames[jNum]);
                seriesCompanyJobs[jNum].ChartType = SeriesChartType.Column;
                seriesCompanyJobs[jNum].ChartArea = "Company Job";
                seriesCompanyJobs[jNum].YValueType = ChartValueType.Int32;

                // Add data points to the series
                for (int cNum = 0; cNum < companiesNum; cNum++)
                {
                    List<Job> thisCompanyJobs = repo.GetJobs(jobNames[jNum], companies[cNum].companyID);
                    seriesCompanyJobs[jNum].Points.AddXY(companies[cNum].name, thisCompanyJobs.Count);
                }

                chartCompany.Series.Add(seriesCompanyJobs[jNum]);
            }

            // Initialize Series of Company Student
            Series seriesCompanyStudent = new Series("Company Student");
            seriesCompanyStudent.ChartType = SeriesChartType.Column;
            seriesCompanyStudent.YValueType = ChartValueType.Int32;

            int[] studentNumOfCompany = new int[companiesNum];

            // Add data points to the series
            for (int i = 0; i < companiesNum; i++)
            {
                List<Student> students = repo.GetStudentsWithCompanyID(companies[i].companyID);
                studentNumOfCompany[i] = students.Count;
            }

            // Add Data Points and Legends of company 
            for (int i = 0; i < companiesNum; i++)
            {
                seriesCompanyStudent.Points.AddXY(companies[i].name, studentNumOfCompany[i]);
                chartCompany.Legends.Add(companies[i].name);
            }

            // Initialize attribute and Add the series to the chart
            seriesCompanyStudent.ChartArea = "Company Student";

            chartCompany.Titles.Add("Company Number of Jobs and Students");
            chartCompany.Series.Add(seriesCompanyStudent);
            chartCompany.ChartAreas[0].AxisX.Title = "Company";
            chartCompany.ChartAreas[0].AxisY.Title = "Job Number";
            chartCompany.ChartAreas[1].AxisX.Title = "Company";
            chartCompany.ChartAreas[1].AxisY.Title = "Student Number";
        }

        // load chart of Job
        private void loadJobSeries(List<string> jobNames)
        {
            chartJob.ChartAreas.Clear();
            chartJob.Legends.Clear();
            chartJob.Series.Clear();
            chartJob.Titles.Clear();

            chartJob.ChartAreas.Add(new ChartArea("Jobs"));

            // Initialize Series of Company Job
            Series seriesJobs = new Series();
            seriesJobs = new Series("Pending Job Total");
            seriesJobs.ChartType = SeriesChartType.Column;
            seriesJobs.ChartArea = "Jobs";
            seriesJobs.YValueType = ChartValueType.Int32;

            Series seriesAccpectJobs = new Series();
            seriesAccpectJobs = new Series("Accepted Job Total");
            seriesAccpectJobs.ChartType = SeriesChartType.Column;
            seriesAccpectJobs.ChartArea = "Jobs";
            seriesAccpectJobs.YValueType = ChartValueType.Int32;

            for (int jNum = 0; jNum < jobNames.Count; jNum++)
            {
                // Add data points to the series
                List<Job> jobs = repo.GetJobs(jobNames[jNum]);
                List<Student> jobStudents = repo.GetStudentsWithJobName(jobNames[jNum]);
                seriesJobs.Points.AddXY(jobNames[jNum], jobs.Count - jobStudents.Count);
                seriesAccpectJobs.Points.AddXY(jobNames[jNum], jobStudents.Count);
            }

            // Add Legends of job 
            foreach(string jobName in jobNames)
            {
                chartJob.Legends.Add(jobName);
            }

            // Add the series to the chart
            chartJob.Series.Add(seriesJobs);
            chartJob.Series.Add(seriesAccpectJobs);
            chartJob.Titles.Add("Job");
            chartJob.ChartAreas[0].AxisX.Title = "Job Type";
            chartJob.ChartAreas[0].AxisY.Title = "Number";
        }

        // load chart of Application
        private void loadApplicationSeries()
        {
            chartApplication.ChartAreas.Clear();
            chartApplication.Legends.Clear();
            chartApplication.Series.Clear();
            chartApplication.Titles.Clear();

            chartApplication.ChartAreas.Add(new ChartArea("Application"));

            // Initialize Series of Company Job
            Series seriesApplications = new Series();
            seriesApplications = new Series("Application");
            seriesApplications.ChartType = SeriesChartType.Column;
            seriesApplications.ChartArea = "Application";
            seriesApplications.YValueType = ChartValueType.Int32;

            // Add data points to the series
            List<ApplicationForm> applications = repo.GetApplications();
            List<ApplicationForm> acceptedApplications = repo.GetApplicationWithStatus("Accepted");
            List<ApplicationForm> pendingApplications = repo.GetApplicationWithStatus("Pending");
            List<ApplicationForm> RejectedApplications = repo.GetApplicationWithStatus("Rejected");
            List<ApplicationForm> TerminatedApplications = repo.GetApplicationWithStatus("Terminated");
            seriesApplications.Points.AddXY("Total", applications.Count);
            seriesApplications.Points.AddXY("Accepted", acceptedApplications.Count);
            seriesApplications.Points.AddXY("Pending", pendingApplications.Count);
            seriesApplications.Points.AddXY("Rejected", RejectedApplications.Count);
            seriesApplications.Points.AddXY("Terminated", TerminatedApplications.Count);

            // Add Legends of application
            chartApplication.Legends.Add("Application Total");
            chartApplication.Legends.Add("Accepted Application Total");
            chartApplication.Legends.Add("Peding Application Total");
            chartApplication.Legends.Add("Rejected Application Total");
            chartApplication.Legends.Add("Terminated Application Total");

            // Add the series to the chart
            chartApplication.Series.Add(seriesApplications);
            chartApplication.Titles.Add("Application");
            chartApplication.ChartAreas[0].AxisX.Title = "Application";
            chartApplication.ChartAreas[0].AxisY.Title = "Student Number";
        }
    }
}
