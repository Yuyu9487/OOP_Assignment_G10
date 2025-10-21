using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;



namespace OOP_Assignment_G10
{
    public partial class StudentForm : Form
    {
        Control stu_activePanel = null;
        string name = "";
        string email = "";
        string password = "";
        string contact = "";
        string studentID = "";
        private User currentUser;
        private Repository repo = new Repository();
        private List<Job> currentJobList; //stores current job list
        public StudentForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            stu_panel_logMain.Location = new Point(120, 0);
            stu_panel_profile.Location = new Point(120, 0);
            stu_panel_evaluation.Location = new Point(120, 0);
            stu_panel_internDetail.Location = new Point(120, 0);
            stu_panel_jobList.Location = new Point(120, 0);
            stu_panel_applications.Location = new Point(120, 0);
            GetStudentID();
            MessageBox.Show($"Welcome, {currentUser.name}!");

        }
        private void GetStudentID()
        {
            List<Student> students = repo.GetStudents();
            foreach (var stu in students)
            {
                if (stu.userID == currentUser.userID)
                {
                    studentID = stu.studentID;
                    break;
                }
            }
        }
        //private AppModel GetStudentApplication(string studentID)
        //{
        //    List<AppModel> applications = repo.GetApplication();
        //    return applications.Where(a => a.studentID == studentID).ToList();
        //}
        private Job GetSelectedJob()
        {
            // Get the selected job id
            ListViewItem selectedItem = stu_lv_jobList.SelectedItems[0];
            string jobID = selectedItem.SubItems[0].Text;

            // Find the job in current list
            return currentJobList.FirstOrDefault(j => j.jobID == jobID);
        }

        private (string name, string location) GetCompanyInfo(string companyID)
        {
            List<Company> companies = repo.GetCompanies();

            var company = companies.FirstOrDefault(c => c.companyID == companyID);
            if (company != null)
                return (company.name, company.location);
            else
                return ("Unknown", "Unknown");
        }

        private void ToggleVisibility(Control component)//Toggle visibility of component
        {
            component.Visible = !component.Visible; 
        }

        private void ToggleEnabled(Control component)  //Toggle enabled of component
        {
            component.Enabled = !component.Enabled;
        }

        private void TogglePanel(Control panel)
        {
            
            if (stu_activePanel != panel)
            {
                if (stu_activePanel != null)
                {
                    ToggleVisibility(stu_activePanel); //hide previous active panel
                }
                stu_activePanel = panel;

            }
            else
            {
                stu_activePanel = null;
            }
            if (stu_panel_internSub.Visible) //hide sub menu if open
            {
                stu_panel_internSub.Hide();
            }
            ToggleVisibility(panel);
        }

        private void MoveActivePanel()
        {  
            if (stu_panel_menu.Visible && stu_activePanel != null)
            {
                stu_activePanel.Parent = this;
                stu_activePanel.Location = new Point(40,0);
            }
            else
            {
                if (stu_activePanel != null)
                stu_activePanel.Location = new Point(120, 0);
            }
        }
        private void stu_btn_hideMenu_Click(object sender, EventArgs e)
        {
            MoveActivePanel();
            stu_panel_menu.Hide();
            stu_panel_internSub.Hide();
        }

        private void stu_btn_showMenu_Click(object sender, EventArgs e)
        {
            MoveActivePanel();
            stu_panel_menu.Show();
        }

        private void stu_btn_internMain_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_internSub);
        }

        //logbook
        private void stu_btn_log_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_logMain);
            
        }
        private bool EntryExists(string week, string day) //for checking in logbook
        {
            foreach (ListViewItem item in stu_lv_logView.Items)
            {
                // Check if week(item) is in list view
                if (item.Text == week)
                {
                    // Check if the day also matches
                    if (item.SubItems[1].Text == day)
                    {
                        return true; // found a match, entry exists
                    }
                }
            }
            return false; // Not found
        }

        private void stu_btn_logAddSave_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(stu_tb_logAddWeek.Text, out int week) )
            {
                MessageBox.Show("Please enter a valid week number.");
            }
            else if (stu_cb_logAddDay.Text == "")
            {
                MessageBox.Show("Please select a day.");
            }
            else if (stu_rtb_logAdd.Text == "")
            {
                MessageBox.Show("Please enter your activity on that day.");
            }
            else if (EntryExists(week.ToString(), stu_cb_logAddDay.Text))
            {
                MessageBox.Show("Entry already exist.");
            }
            else
            {
                // Add the log entry to the ListView
                ListViewItem item = new ListViewItem(week.ToString());
                item.SubItems.Add(stu_cb_logAddDay.Text);
                item.SubItems.Add(stu_rtb_logAdd.Text);
                stu_lv_logView.Items.Add(item);
                SortLogbook();
                MessageBox.Show("Log entry added successfully.");
                
                ToggleVisibility(stu_panel_logAdd);
                stu_tb_logAddWeek.Text = "";
                stu_cb_logAddDay.SelectedIndex = -1;
                stu_rtb_logAdd.Text = "";
            }
        }
        private void SortLogbook()
        {
            string[] days = {"Monday","Tuesday","Wednesday","Thursday","Friday","Saturday","Sunday"};
            //reset first, because by default it sorts by alphabetical order, make like 1, 10 instead of 1, 2
            stu_lv_logView.Sorting = System.Windows.Forms.SortOrder.None; 
            stu_lv_logView.ListViewItemSorter = Comparer<ListViewItem>.Create((a, b) =>
            {
                int weekA = int.Parse(a.Text);
                int weekB = int.Parse(b.Text);

                //compare week
                int result = weekA.CompareTo(weekB); //return -1,0,1
                if (result != 0) 
                    return result; //different week, -1 is A<B 0 is A=B, 1 is A>B

                //same week, compare day
                int dayA = Array.IndexOf(days, a.SubItems[1].Text);
                int dayB = Array.IndexOf(days, b.SubItems[1].Text);
                return dayA.CompareTo(dayB);
            });
            stu_lv_logView.Sort(); //sort using new sorter
        } //Sort the logbook according to week,day


        private void stu_btn_logAddExit_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logAdd);
        }//exit

        private void stu_btn_logAdd_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logAdd);
        }

        private void stu_btn_logRemove_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logDlt);
            if (stu_lv_logView.SelectedItems != null && stu_lv_logView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = stu_lv_logView.SelectedItems[0];
                stu_tb_logDltWeek.Text = selectedItem.Text;
                stu_cb_logDltDay.Text = selectedItem.SubItems[1].Text;
                stu_btn_logDlt.PerformClick();
            }
            else
            {
                stu_tb_logDltWeek.Text = "";
                stu_cb_logDltDay.SelectedIndex = -1;
            }
        }
        

        private void stu_btn_logDltExit_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logDlt);
        }

        private void stu_btn_logDlt_Click(object sender, EventArgs e)
        {
            
            if (EntryExists(stu_tb_logDltWeek.Text, stu_cb_logDltDay.Text))
            {
                foreach (ListViewItem item in stu_lv_logView.Items)
                {
                    if (item.Text == stu_tb_logDltWeek.Text && item.SubItems[1].Text == stu_cb_logDltDay.Text)
                    {
                        stu_lv_logView.Items.Remove(item);
                        MessageBox.Show($"Entry of Week {stu_tb_logDltWeek.Text} on {stu_cb_logDltDay.Text} deleted successfully.");
                        break; // Exit the loop after removing the item
                    }
                }
                ToggleVisibility(stu_panel_logDlt);
                stu_tb_logDltWeek.Text = "";
                stu_cb_logAddDay.SelectedIndex = -1;
            }
            else
            {
                MessageBox.Show("Entry does not exist.");
            }
            
        }

        private void stu_btn_logEditSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(stu_tb_logEditWeek.Text, out int week))
            {
                MessageBox.Show("Please enter a valid week number.");
            }
            else if (stu_cb_logEditDay.Text == "")
            {
                MessageBox.Show("Please select a day.");
            }
            else if (EntryExists(stu_tb_logEditWeek.Text, stu_cb_logEditDay.Text))
            {
                foreach (ListViewItem item in stu_lv_logView.Items)
                {
                    if (item.Text == stu_tb_logEditWeek.Text && item.SubItems[1].Text == stu_cb_logEditDay.Text)
                    {
                        MessageBox.Show("Entry found.");
                        ToggleVisibility(stu_btn_logEditCancel);
                        ToggleVisibility(stu_btn_logEditSearch);
                        ToggleEnabled(stu_tb_logEditWeek);
                        ToggleEnabled(stu_cb_logEditDay);
                        ToggleEnabled(stu_rtb_logEdit);
                        ToggleEnabled(stu_btn_logEditSave);
                        stu_rtb_logEdit.Text = item.SubItems[2].Text; // Load existing activity into edit box
                        
                        break; // Exit the loop after removing the item
                    }
                }
            }
            else
            {
                MessageBox.Show("Entry does not exist.");
            }
        }

        private void stu_btn_logEditSave_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem oldRecord in stu_lv_logView.Items)
            {
                if (oldRecord.Text == stu_tb_logEditWeek.Text && oldRecord.SubItems[1].Text == stu_cb_logEditDay.Text)
                {
                    if (stu_rtb_logEdit.Text == "")
                    {
                        MessageBox.Show("Activity cannot be empty.");
                        return;
                    }
                    oldRecord.SubItems[2].Text = stu_rtb_logEdit.Text;
                    break; // Exit the loop after removing the item
                }
            }
            SortLogbook();
            MessageBox.Show("Log entry edited successfully.");

            //reset every thing
            ToggleVisibility(stu_panel_logEdit);
            stu_tb_logEditWeek.Text = "";
            stu_cb_logEditDay.SelectedIndex = -1;
            stu_rtb_logEdit.Text = "";
            ToggleEnabled(stu_tb_logEditWeek);
            ToggleEnabled(stu_cb_logEditDay);
            ToggleEnabled(stu_rtb_logEdit);
            ToggleEnabled(stu_btn_logEditSave);
            stu_btn_logEditCancel.Visible = false;
            stu_btn_logEditSearch.Visible = true;
        }

        private void stu_btn_logEdit_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logEdit);
            if (stu_lv_logView.SelectedItems != null && stu_lv_logView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = stu_lv_logView.SelectedItems[0];
                stu_tb_logEditWeek.Text = selectedItem.Text;
                stu_cb_logEditDay.Text = selectedItem.SubItems[1].Text;
                stu_btn_logEditSearch.PerformClick();
            }
            else
            {
                stu_tb_logEditWeek.Text = "";
                stu_cb_logEditDay.SelectedIndex = -1;
            }
            
        }

        private void stu_btn_logEditExit_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logEdit);
            stu_btn_logEditCancel.PerformClick();
        }

        private void stu_btn_logEditCancel_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_btn_logEditCancel);
            ToggleVisibility(stu_btn_logEditSearch);
            ToggleEnabled(stu_tb_logEditWeek);
            ToggleEnabled(stu_cb_logEditDay);
            ToggleEnabled(stu_rtb_logEdit);
            ToggleEnabled(stu_btn_logEditSave);
            stu_tb_logEditWeek.Text = "";
            stu_cb_logEditDay.SelectedIndex = -1;
            stu_rtb_logEdit.Text = "";
        }


        //profile
        private void stu_btn_profile_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_profile);
            stu_profile_Load();

        }
        private void stu_profile_Load() //reset
        {
            stu_tb_profileName.Enabled = false;
            stu_tb_profileEmail.Enabled = false;
            stu_tb_profilePass.Enabled = false;
            stu_tb_profileContact.Enabled = false;
            
            foreach (User u in repo.GetUsers())
            {
                if (u.userID == currentUser.userID)
                {
                    name = u.name;
                    email = u.email;
                    password = u.password;
                    contact = u.contact;
                    break;
                }
            }
            stu_tb_profileName.Text = name;
            stu_tb_profileEmail.Text = email;
            stu_tb_profilePass.Text = "********";
            stu_tb_profileContact.Text = contact;
            stu_btn_profileShowPass.Text = "Show";
            stu_btn_profileShowPass.Visible = true;
            stu_btn_profileHidePass.Visible = false;
            stu_btn_profileEdit.Visible = true;
            stu_btn_profileEditSave.Visible = false;
            stu_btn_profileEditCancel.Visible = false;
        }
        private void stu_btn_profileEdit_Click(object sender, EventArgs e)
        {
            ToggleEnabled(stu_tb_profileName);
            ToggleEnabled(stu_tb_profileEmail);
            ToggleEnabled(stu_tb_profileContact);
            ToggleVisibility(stu_btn_profileEdit);
            ToggleVisibility(stu_btn_profileEditSave);
            ToggleVisibility(stu_btn_profileEditCancel);
            stu_btn_profileShowPass.Visible = true;
            stu_btn_profileShowPass.Text = "Edit";
            stu_btn_profileHidePass.Visible = false;
            stu_tb_profileName.Text = name;
            stu_tb_profileEmail.Text = email;
            stu_tb_profilePass.Text = "********";
            stu_tb_profileContact.Text = contact;

        }

        private void stu_btn_profileShowPass_Click(object sender, EventArgs e)
        {
            if (stu_btn_profileShowPass.Text == "Edit")
            {
                ToggleEnabled(stu_tb_profilePass);
            }
            ToggleVisibility(stu_btn_profileShowPass);
            ToggleVisibility(stu_btn_profileHidePass);
            stu_tb_profilePass.Text = password;


        }

        private void stu_btn_profileHidePass_Click(object sender, EventArgs e)
        {
            if (stu_btn_profileShowPass.Text == "Edit")
            {
                ToggleEnabled(stu_tb_profilePass);
            }
            ToggleVisibility(stu_btn_profileShowPass);
            ToggleVisibility(stu_btn_profileHidePass);
            stu_tb_profilePass.Text = "********";
        }

        private void stu_btn_profileEditCancel_Click(object sender, EventArgs e)
        {
            stu_profile_Load();
        }

        private void stu_btn_profileEditSave_Click(object sender, EventArgs e)
        {
            if (stu_tb_profileName.Text == "")
                MessageBox.Show("Name cannot be empty.");
            else if (stu_tb_profileEmail.Text == "") //need check with db!!
                MessageBox.Show("Email cannot be empty.");
            else if (stu_tb_profilePass.Text == "")
                MessageBox.Show("Password cannot be empty.");
            else if (stu_tb_profileContact.Text != "" && !stu_tb_profileContact.Text.All(char.IsDigit)) //contact can be empty but must be number
                MessageBox.Show("Contact must be numeric.");
            else
            {
                name = stu_tb_profileName.Text;
                if (stu_tb_profilePass.Enabled)//only change password if textbox is enabled
                {
                    password = stu_tb_profilePass.Text;
                }
                email = stu_tb_profileEmail.Text;
                contact = stu_tb_profileContact.Text;
                MessageBox.Show("Profile updated successfully.");
                stu_profile_Load();
            }
                
        }

        //Evaluation
        private void stu_btn_internEvaluation_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_evaluation);
        }

        //Intern Detail
        private void stu_btn_internDetail_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_internDetail);
            
        }


        //Intern Job List
        private void stu_btn_internJobList_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_jobList);
            stu_cb_jobListRole.SelectedIndex = 0;
            stu_cb_jobListQualification.SelectedIndex = 0;
            stu_tb_jobListSalary.Text = "";
            importJobsToJobList();
        }
        
        private void importJobsToJobList()
        {
            stu_lv_jobList.Items.Clear();
            var companyName = "";
            List<Job> jobs = repo.GetJobsWithOpen(true);
            List<Company> companies = repo.GetCompanies();
            foreach (var job in jobs) 
            {
                //add all job
                foreach (var company in companies)
                {
                    if (company.companyID == job.companyID)
                    {
                        companyName = company.name;
                        break;
                    }
                }
                ListViewItem item = new ListViewItem(job.jobID);
                item.SubItems.Add(companyName);
                item.SubItems.Add(job.name);
                item.SubItems.Add(job.quanlification);
                item.SubItems.Add(job.startSalary.ToString());
                stu_lv_jobList.Items.Add(item);
                if (stu_cb_jobListRole.Items.Contains(job.name) == false)
                {
                    stu_cb_jobListRole.Items.Add(job.name); //add role to filter list
                }

                if (stu_cb_jobListRole.SelectedIndex > 0) //filter role
                {
                    if (job.name != stu_cb_jobListRole.SelectedItem.ToString())
                    {
                        stu_lv_jobList.Items.Remove(item);
                        continue; //skip to next job
                    }
                }
                if (stu_cb_jobListQualification.Items.Contains(job.quanlification) == false)
                {
                    stu_cb_jobListQualification.Items.Add(job.quanlification); 
                }

                if (stu_cb_jobListQualification.SelectedIndex > 0) 
                {
                    if (job.quanlification != stu_cb_jobListQualification.SelectedItem.ToString())
                    {
                        stu_lv_jobList.Items.Remove(item);
                        continue; //skip to next job
                    }
                }
                if (stu_tb_jobListSalary.Text != "")
                {
                    if (int.TryParse(stu_tb_jobListSalary.Text, out int salary))
                    {
                        if (job.startSalary < salary)
                        {
                            stu_lv_jobList.Items.Remove(item);
                            continue; //skip to next job
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid salary.");
                        stu_tb_jobListSalary.Text = "";
                        break;
                    }

                }
                currentJobList = jobs; //store current job list
            }

        }
        private void stu_btn_jobListApplyDetailCancel_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_jobListApplyDetail);
        }

        //job application date calculation
        private bool isUpdatingDate = false;
        private void ChangeDate(string changed)
        {
            if (isUpdatingDate) return; // Prevent loop
            try
            {
                isUpdatingDate = true;
                if (changed == "start" || changed == "duration")
                {
                    if (double.TryParse(stu_tb_jobListApplyDetail.Text, out double days))
                    {
                        stu_dtp_jobListApplyDetailEnd.Value = stu_dtp_jobListApplyDetailStart.Value.AddDays(days);
                    }
                    else//empty or invalid
                    {
                        MessageBox.Show("Please enter a valid number of days.");
                        stu_tb_jobListApplyDetail.Text = "";
                    }
                }
                else
                {
                    if (double.TryParse(stu_tb_jobListApplyDetail.Text, out double days))
                    {
                        stu_dtp_jobListApplyDetailStart.Value = stu_dtp_jobListApplyDetailStart.Value.Subtract((TimeSpan.FromDays(days)));
                    }
                    else//empty or invalid
                    {
                        MessageBox.Show("Please enter a valid number of days.");
                        stu_dtp_jobListApplyDetailEnd.Value = stu_dtp_jobListApplyDetailStart.Value; //initialize end date
                        stu_tb_jobListApplyDetail.Text = "";
                    }
                }
            }
            finally
            {
                isUpdatingDate = false; // always reset
            }
        }
        private void stu_dtp_jobListApplyDetailStart_ValueChanged(object sender, EventArgs e)
        {
            ChangeDate("start");
        }

        private void stu_tb_jobListApplyDetail_TextChanged(object sender, EventArgs e)
        {
            if (stu_tb_jobListApplyDetail.Text == "") return; //skip if empty
            ChangeDate("duration");
        }

        private void stu_dtp_jobListApplyDetailEnd_ValueChanged(object sender, EventArgs e)
        {
            //won't run when initialize
            if (stu_dtp_jobListApplyDetailEnd.Value != stu_dtp_jobListApplyDetailStart.Value) 
                ChangeDate("end");
            
        }

        private void stu_btn_jobListApplyDetailApply_Click(object sender, EventArgs e)
        {
            Job selectedJob = GetSelectedJob();
            var (companyName, companyLocation) = GetCompanyInfo(selectedJob.companyID);
            stu_lbl_jobListApplyCompany.Text = companyName;
            stu_lbl_jobListApplyRole.Text = selectedJob.name;
            if (stu_tb_jobListApplyDetail.Text == "")
            {
                MessageBox.Show("Please enter duration.");
            }
            else if (double.TryParse(stu_tb_jobListApplyDetail.Text, out double days) && (days < 60))
            {
                MessageBox.Show("Duration must be at least 60 days.");
            }
            else if (string.IsNullOrEmpty(stu_rtb_jobListApplyDetail.Text))
            {
                MessageBox.Show("Please enter your reason for application.");
            }
            else
            {//submit and initialize
                MessageBox.Show("Application submitted successfully.");
                ToggleVisibility(stu_panel_jobListApplyDetail);
                ToggleVisibility(stu_panel_jobListInfo); //back to joblist
                isUpdatingDate = true; // Prevent triggering ChangeDate during reset
                stu_tb_jobListApplyDetail.Text = "";
                stu_rtb_jobListApplyDetail.Text = "";
                stu_dtp_jobListApplyDetailStart.Value = DateTime.Now;
                stu_dtp_jobListApplyDetailEnd.Value = DateTime.Now;
                isUpdatingDate = false;
            }
        }

        private void stu_btn_jobListInfo_Click(object sender, EventArgs e)
        {
            if (stu_lv_jobList.SelectedItems != null && stu_lv_jobList.SelectedItems.Count > 0)
            {
                Job selectedJob = GetSelectedJob();
                var (companyName, companyLocation) = GetCompanyInfo(selectedJob.companyID);
                stu_lbl_jobListInfoCompany.Text = companyName;
                stu_lbl_jobListInfoRole.Text = selectedJob.name;
                stu_lbl_jobListInfoQualification.Text = selectedJob.quanlification;
                stu_lbl_jobListInfoLocation.Text = companyLocation;
                stu_lbl_jobListInfoMinSalary.Text = selectedJob.startSalary.ToString();
                stu_lbl_jobListInfoMaxSalary.Text = selectedJob.endSalart.ToString();
                stu_rtb_jobListInfo.Text = selectedJob.jobTask;
                ToggleVisibility(stu_panel_jobListInfo);
            }
            else
            {
                MessageBox.Show("Please select a job listing to view details.");
            }
            
        }

        private void stu_btn_jobListInfoApply_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_jobListApplyDetail);

        }

        private void stu_btn_jobListInfoCancel_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_jobListInfo);
        }

        //Intern Status
        private void importApplications()
        {
            stu_lv_applications.Items.Clear();
            var companyName = "";
            
            List<Job> jobs = repo.GetJobsWithOpen(true);
            List<Company> companies = repo.GetCompanies();
            foreach (var job in jobs)
            {
                //add all job
                foreach (var company in companies)
                {
                    if (company.companyID == job.companyID)
                    {
                        companyName = company.name;
                        break;
                    }
                }
                ListViewItem item = new ListViewItem(job.jobID);
                item.SubItems.Add(companyName);
                item.SubItems.Add(job.name);
                item.SubItems.Add(job.quanlification);
                item.SubItems.Add(job.startSalary.ToString());
                stu_lv_jobList.Items.Add(item);
                if (stu_cb_jobListRole.Items.Contains(job.name) == false)
                {
                    stu_cb_jobListRole.Items.Add(job.name); //add role to filter list
                }

                if (stu_cb_jobListRole.SelectedIndex > 0) //filter role
                {
                    if (job.name != stu_cb_jobListRole.SelectedItem.ToString())
                    {
                        stu_lv_jobList.Items.Remove(item);
                        continue; //skip to next job
                    }
                }
                if (stu_cb_jobListQualification.Items.Contains(job.quanlification) == false)
                {
                    stu_cb_jobListQualification.Items.Add(job.quanlification);
                }

                if (stu_cb_jobListQualification.SelectedIndex > 0)
                {
                    if (job.quanlification != stu_cb_jobListQualification.SelectedItem.ToString())
                    {
                        stu_lv_jobList.Items.Remove(item);
                        continue; //skip to next job
                    }
                }
                if (stu_tb_jobListSalary.Text != "")
                {
                    if (int.TryParse(stu_tb_jobListSalary.Text, out int salary))
                    {
                        if (job.startSalary < salary)
                        {
                            stu_lv_jobList.Items.Remove(item);
                            continue; //skip to next job
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid salary.");
                        stu_tb_jobListSalary.Text = "";
                        break;
                    }

                }
                currentJobList = jobs; //store current job list
            }
        }
        private void stu_btn_internStatus_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_applications);
            

        }
        private void stu_SortApplication()
        {
            string[] status = { "Accepted", "Pending", "Rejected" };
            //reset first, because by default it sorts by alphabetical order
            stu_lv_applications.Sorting = System.Windows.Forms.SortOrder.None;
            stu_lv_applications.ListViewItemSorter = Comparer<ListViewItem>.Create((a, b) =>
            {
                //same week, compare day
                int statusA = Array.IndexOf(status, a.SubItems[3].Text);
                int statusB = Array.IndexOf(status, b.SubItems[3].Text);
                return statusA.CompareTo(statusB);
            });
            stu_lv_logView.Sort(); //sort using new sorter
        } //Sort the applications according to status
        private void stu_cb_applicationsStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            stu_SortApplication();
            //add filter later!!!
        }

        private void stu_btn_applicationsInfo_Click(object sender, EventArgs e)
        {
            if (stu_lv_applications.SelectedItems != null && stu_lv_applications.SelectedItems.Count > 0)
            {
                //ListViewItem selectedItem = stu_lv_jobList.SelectedItems[0];
                //stu_lbl_jobListInfoCompany.Text = selectedItem.SubItems[0].Text;
                //stu_lbl_jobListInfoCompany.Text = selectedItem.SubItems[1].Text;
                //stu_lbl_jobListInfoRole.Text = selectedItem.SubItems[2].Text;
                //stu_lbl_jobListInfoLocation.Text = selectedItem.SubItems[3].Text;
                //stu_lbl_jobListInfoSalary.Text = selectedItem.SubItems[4].Text;
                //stu_rtb_jobListInfoDesc.Text = selectedItem.SubItems[5].Text;
                //ToggleVisibility(stu_panel_jobListInfo);

                if (stu_lbl_applicationsInfoResponse.Text == "Accepted")//cant delete application that user has accepted
                    stu_btn_applicationsInfoDelete.Enabled = false;
                if (stu_lbl_applicationsInfoStatus.Text == "Accepted" && stu_lbl_applicationsInfoResponse.Text != "Accepted")
                    stu_btn_applicationsInfoAccept.Enabled = true; //avoid user reapplying accepted application

                foreach (ListViewItem item in stu_lv_applications.Items)
                {
                    if (item.SubItems[8].ToString() == "Accepted")
                    {
                        stu_btn_applicationsInfoAccept.Enabled = false;
                        break; //Not allowed to accept more than one internship
                    }
                }

                
            }
            else
            {
                MessageBox.Show("Please select an application to view details.");
            }
            ToggleVisibility(stu_panel_applicationsInfo);
        }

        private void stu_btn_applicationsInfoCancel_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_applicationsInfo);
            stu_btn_applicationsInfoDelete.Enabled = true;
            stu_btn_applicationsInfoAccept.Enabled = false;
        }

        private void stu_btn_applicationsInfoDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to delete this application?",
            "Confirm Deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
            if (result == DialogResult.Yes) // Proceed with deletion
            {
                MessageBox.Show("Application deleted successfully.");
                ToggleVisibility(stu_panel_applicationsInfo);
                //delete record from db
            }
        }

        private void stu_btn_applicationsInfoAccept_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to accept this application?",
            "You can only have one internship!",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
            if (result == DialogResult.Yes) // Accept the application
            {
                MessageBox.Show("Application accepted successfully, congrats!");
                ToggleVisibility(stu_panel_applicationsInfo);
                //accept record from db
            }
        }

        private void stu_cb_jobListRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            importJobsToJobList();
        }

        private void stu_cb_jobListQualification_SelectedIndexChanged(object sender, EventArgs e)
        {
            importJobsToJobList();
        }

        private void stu_tb_jobListSalary_TextChanged(object sender, EventArgs e)
        {
            importJobsToJobList();
        }
    }
}
