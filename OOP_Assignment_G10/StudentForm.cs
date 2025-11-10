using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10
{
    public partial class StudentForm : Form
    {
        Control stu_activePanel = null;
        string name = "";
        string email = "";
        string password = "";
        string contact = "";
        int studentID = 0;
        int studentSV = 0;
        int studentJob = 0;
        private List<Logbook> logbooks;
        private List<Evaluation> evaluations;
        private List<Supervisor> supervisors;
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
            GetStudentInfo();
            MessageBox.Show($"Welcome, {currentUser.name}!");

        }
        private void GetStudentInfo()
        {
            List<Student> students = repo.GetStudents();
            foreach (var stu in students)
            {
                if (stu.userID == currentUser.userID)
                {
                    studentID = stu.studentID;
                    studentSV = stu.supervisorID;
                    studentJob = stu.jobID;
                    break;
                }
            }
        }

        private ApplicationForm GetSelectedApplication()
        {
            // Get the selected application id
            ListViewItem selectedItem = stu_lv_applications.SelectedItems[0];
            int applicationID = int.Parse(selectedItem.SubItems[0].Text);
            // Find the application in current list
            List<ApplicationForm> applications = repo.GetApplications();
            return applications.FirstOrDefault(a => a.applicationID == applicationID);
        }
        private Job GetSelectedJob()
        {
            // Get the selected job id
            ListViewItem selectedItem = stu_lv_jobList.SelectedItems[0];
            int jobID = int.Parse(selectedItem.SubItems[0].Text);

            // Find the job in current list
            return currentJobList.FirstOrDefault(j => j.jobID == jobID);
        }
        private (string name, string location) GetCompanyInfo(int companyID)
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
        private void importLogBook()
        {
            stu_lv_logView.Items.Clear();
            logbooks = repo.GetLogsWithStudentID(studentID);

            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            logbooks.Sort((a, b) =>
            {
                int weekA = a.week;
                int weekB = b.week;

                //compare week
                int result = weekA.CompareTo(weekB); //return -1,0,1
                if (result != 0)
                    return result; //different week, -1 is A<B 0 is A=B, 1 is A>B

                //same week, compare day
                int dayA = Array.IndexOf(days, a.day);
                int dayB = Array.IndexOf(days, b.day);
                return dayA.CompareTo(dayB);
            });

            foreach (var log in logbooks)
            {
                //add all logs
                ListViewItem item = new ListViewItem(log.week.ToString());
                item.SubItems.Add(log.day);
                item.SubItems.Add(log.activity);
                stu_lv_logView.Items.Add(item);
            }
        }
        private void stu_btn_log_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_logMain);
            importLogBook();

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
                Logbook log = new Logbook()
                {
                    studentID = studentID,
                    week = week,
                    day = stu_cb_logAddDay.Text,
                    activity = stu_rtb_logAdd.Text
                };

                repo.CreateLogbook(log);

                MessageBox.Show("Log entry added successfully.");
                importLogBook();
                ToggleVisibility(stu_panel_logAdd);
                stu_tb_logAddWeek.Text = "";
                stu_cb_logAddDay.SelectedIndex = -1;
                stu_rtb_logAdd.Text = "";
            }
        }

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
            if (stu_lv_logView.SelectedIndices != null && stu_lv_logView.SelectedItems.Count > 0)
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
            if(stu_lv_logView.SelectedIndices != null && stu_lv_logView.SelectedIndices.Count > 0) //select from list view
            {
                int logID = logbooks[stu_lv_logView.SelectedItems[0].Index].logID;
                repo.DeleteLogbook(logID); //log and lv is sorted the same way, so index is the same
                ToggleVisibility(stu_panel_logDlt);
                stu_tb_logDltWeek.Text = "";
                stu_cb_logAddDay.SelectedIndex = -1;
            }
            else if (EntryExists(stu_tb_logDltWeek.Text, stu_cb_logDltDay.Text)) //manual input
            {
                foreach (ListViewItem item in stu_lv_logView.Items)
                {
                    if (item.Text == stu_tb_logDltWeek.Text && item.SubItems[1].Text == stu_cb_logDltDay.Text)
                    {
                        int index = stu_lv_logView.Items.IndexOf(item);
                        int logID = logbooks[index].logID;
                        repo.DeleteLogbook(logID); //get the current item index based on week and day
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
            importLogBook();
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
                    int index = stu_lv_logView.Items.IndexOf(oldRecord);
                    int logID = logbooks[index].logID;
                    repo.UpdateLogbook(logID, stu_rtb_logEdit.Text);
                    break; // Exit the loop after removing the item
                }
            }
            importLogBook();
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
                User update = new User()
                {
                    userID = currentUser.userID,
                    name = name,
                    email = email,
                    password = password,
                    contact = contact,
                    role = currentUser.role
                };
                repo.UpdateUser(update);
                MessageBox.Show("Profile updated successfully.");
                stu_profile_Load();
            }
                
        }

        

        //Intern Detail
        private void stu_btn_internDetail_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_internDetail);
            if (studentJob != 0)
            {
                ApplicationForm acceptedJob = repo.GetApplications().FirstOrDefault(a => a.studentID == studentID && a.userResponse == "Accepted");
                Job job = repo.GetJobs().FirstOrDefault(j => j.jobID == acceptedJob.jobID);
                var (companyName, companyLocation) = GetCompanyInfo(job.companyID);
                stu_lbl_internDetailCompany.Text = companyName;
                stu_lbl_internDetailLocation.Text = companyLocation;
                stu_lbl_internDetailRole.Text = job.name;
                stu_lbl_internDetailQualification.Text = job.qualification;
                stu_lbl_internDetailSalary.Text = acceptedJob.salary.ToString();
                stu_lbl_internDetailStart.Text = acceptedJob.startDate.ToString("yyyy-MM-dd");
                stu_lbl_internDetailDuration.Text = acceptedJob.duration.ToString();
                stu_lbl_internDetailEnd.Text = acceptedJob.startDate.AddDays(acceptedJob.duration).ToString("yyyy-MM-dd");
                stu_rtb_internDetail.Text = job.jobTask;
            }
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
            
            List<Job> jobs = repo.GetJobsWithStatus(true);
            foreach (var job in jobs) 
            {
                //add all job
                var (companyName, companyLocation) = GetCompanyInfo(job.companyID);
                ListViewItem item = new ListViewItem(job.jobID.ToString());
                item.SubItems.Add(companyName);
                item.SubItems.Add(job.name);
                item.SubItems.Add(job.qualification);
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
                if (stu_cb_jobListQualification.Items.Contains(job.qualification) == false)
                {
                    stu_cb_jobListQualification.Items.Add(job.qualification); 
                }

                if (stu_cb_jobListQualification.SelectedIndex > 0) 
                {
                    if (job.qualification != stu_cb_jobListQualification.SelectedItem.ToString())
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
                stu_lbl_jobListInfoQualification.Text = selectedJob.qualification;
                stu_lbl_jobListInfoLocation.Text = companyLocation;
                stu_lbl_jobListInfoMinSalary.Text = selectedJob.startSalary.ToString();
                stu_lbl_jobListInfoMaxSalary.Text = selectedJob.endSalary.ToString();
                stu_rtb_jobListInfo.Text = selectedJob.jobTask;
                ToggleVisibility(stu_panel_jobListInfo);
                if (studentJob != 0)
                    stu_btn_jobListInfoApply.Enabled = false; //only one job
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
            List<ApplicationForm> applications = repo.GetApplications();
            List<Job> jobs = repo.GetJobs();

            foreach (var app in applications)
            {
                if (app.studentID != studentID) //only load current student's application
                    continue;
                //add all application
                Job job = jobs.FirstOrDefault(j => j.jobID == app.jobID); //join job table
                if (job == null) continue;
                var (companyName, companyLocation) = GetCompanyInfo(job.companyID);
                ListViewItem item = new ListViewItem(app.applicationID.ToString());
                item.SubItems.Add(companyName);
                item.SubItems.Add(job.name);
                item.SubItems.Add(app.salary.ToString());
                item.SubItems.Add(app.status);
                item.SubItems.Add(app.userResponse);
                stu_lv_applications.Items.Add(item);

                if (stu_cb_applicationsStatus.SelectedIndex > 0) //filter status
                {
                    if (app.status != stu_cb_applicationsStatus.SelectedItem.ToString())
                    {
                        stu_lv_applications.Items.Remove(item);
                        continue; //skip to next application
                    }
                }

            }

        }
        private void stu_btn_internStatus_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_applications);
            stu_cb_applicationsStatus.SelectedIndex = 0;
            importApplications();
            

        }
        private void stu_SortApplication()
        {
            string[] status = { "Accepted", "Pending", "Rejected" };
            stu_lv_applications.Sorting = System.Windows.Forms.SortOrder.None;
            stu_lv_applications.ListViewItemSorter = Comparer<ListViewItem>.Create((a, b) =>
            {
                int statusA = Array.IndexOf(status, a.SubItems[3].Text);
                int statusB = Array.IndexOf(status, b.SubItems[3].Text);
                return statusA.CompareTo(statusB);
            });
            stu_lv_logView.Sort(); //sort using new sorter
        } //Sort the applications according to status
        private void stu_cb_applicationsStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            importApplications();
            stu_SortApplication();
        }

        private void stu_btn_applicationsInfo_Click(object sender, EventArgs e)
        {
            if (stu_lv_applications.SelectedItems != null && stu_lv_applications.SelectedItems.Count > 0)
            {
                ApplicationForm selectedApp = GetSelectedApplication();
                Job job = repo.GetJobs().FirstOrDefault(j => j.jobID == selectedApp.jobID);
                var (companyName, companyLocation) = GetCompanyInfo(job.companyID);
                stu_lbl_applicationsInfoCompany.Text = companyName;
                stu_lbl_applicationsInfoRole.Text = job.name;
                stu_lbl_applicationsInfoStatus.Text = selectedApp.status;
                stu_lbl_applicationsInfoSalary.Text = selectedApp.salary.ToString();
                stu_lbl_applicationsInfoStart.Text = selectedApp.startDate.ToString("yyyy-MM-dd");
                stu_lbl_applicationsInfoDuration.Text = selectedApp.duration.ToString();
                stu_lbl_applicationsInfoEnd.Text = selectedApp.startDate.AddDays(selectedApp.duration).ToString("yyyy-MM-dd");
                stu_lbl_applicationsInfoResponse.Text = selectedApp.userResponse;
                stu_rtb_applicationsInfo.Text = job.jobTask;

                if (stu_lbl_applicationsInfoResponse.Text == "Accepted")//cant delete application that user has accepted
                    stu_btn_applicationsInfoDelete.Enabled = false;
                if (stu_lbl_applicationsInfoStatus.Text == "Accepted" && stu_lbl_applicationsInfoResponse.Text != "Accepted")
                    stu_btn_applicationsInfoAccept.Enabled = true; //avoid user reapplying accepted application

                //foreach (ListViewItem item in stu_lv_applications.Items)
                //{
                //    if (item.SubItems[5].ToString() == "Accepted")
                //    {
                //        stu_btn_applicationsInfoAccept.Enabled = false;
                //        break; //Not allowed to accept more than one internship
                //    }
                //}
                if (studentJob != 0)
                    stu_btn_applicationsInfoAccept.Enabled = false;

                ToggleVisibility(stu_panel_applicationsInfo);
            }
            else
            {
                MessageBox.Show("Please select an application to view details.");
            }
            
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

        //Evaluation
        private void stu_btn_internEvaluation_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_evaluation);
            stu_cb_evaluationSV.Enabled = false;
            if (repo.GetStudentSupervisor(studentID).Count == 0) //user dont have sv
            {
                stu_cb_evaluationSV.Enabled = true;
                stu_cb_evaluationSV.Items.Clear();
                foreach (User u in repo.GetUsers())
                {
                    foreach (Supervisor sv in repo.GetSupervisor())
                        if (u.userID == sv.userID)
                        {
                            stu_cb_evaluationSV.Items.Add(u.name);
                            break;
                        }
                }
            }
            else
            {
                foreach (Supervisor sv in repo.GetSupervisor())
                {

                    if (sv.supervisorID == studentSV)
                    {
                        foreach (User u in repo.GetUsers()) //user have sv
                        {
                            if (sv.userID == u.userID)
                            {
                                stu_cb_evaluationSV.Text = u.name;
                                break;
                            }
                        }
                    }
                }
                Evaluation evaluation = repo.GetEvaluationWithStudentID(studentID);
                if (evaluation != null) //user has evaluation
                {
                    stu_lbl_evaluationMarks.Text = evaluation.marks.ToString();
                    stu_rtb_evaluation.Text = evaluation.feedback;
                }
                else //user dont have evaluation
                    MessageBox.Show("Your supervisor has not evaluated you yet.");
            }
        }
        private void stu_cb_evaluationSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            $"Choose {stu_cb_evaluationSV.Text} as your supervisor to evaluate your performance?",
            "Are you sure?",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
            if (result == DialogResult.Yes) // choose SV
            {
                MessageBox.Show($"You have chosen {stu_cb_evaluationSV.Text} as your supervisor!");
                foreach (User u in repo.GetUsers())
                {
                    foreach (Supervisor sv in repo.GetSupervisor())
                        if (u.name == stu_cb_evaluationSV.Text)
                        {
                            Student update = new Student()
                            {
                                studentID = studentID,
                                userID = currentUser.userID,
                                jobID = studentJob,
                                supervisorID = sv.supervisorID
                            };
                            repo.UpdateStudent(update);
                            TogglePanel(stu_panel_evaluation);
                            break;
                        }
                }
            }
        }
    }
}
