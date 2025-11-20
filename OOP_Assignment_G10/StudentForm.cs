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
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10
{
    public partial class StudentForm : Form
    {
        Control stu_activePanel = null;

        private Student studentInfo; //store current student info
        private List<Logbook> logbooks; //stores current user's list
        private List<ApplicationForm> applications; //for lists of applications
        private ApplicationForm selectedApplication; //for when just one
        private Job selectedJob; //for when just one
        private Job selectedJobForJobList; //for use in joblist to avoid confusion 
        private List<Job> jobs; //stores current job list
        private User currentUser; //store current user info
        private Repository repo = new Repository();
        
        public StudentForm(User user)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            HoverEffect.Apply(this);// use for hover effect
            currentUser = user; //stores data of current user
            stu_panel_logMain.Location = new Point(120, 0); //initialize all panel location
            stu_panel_profile.Location = new Point(120, 0);
            stu_panel_evaluation.Location = new Point(120, 0);
            stu_panel_internDetail.Location = new Point(120, 0);
            stu_panel_jobList.Location = new Point(120, 0);
            stu_panel_applications.Location = new Point(120, 0);
            stu_ib_background.Location = new Point(170, 0);
            studentInfo = repo.GetStudent(currentUser.userID);
            MessageBox.Show($"Welcome, {currentUser.name}!");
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
        private void MoveActivePanel() //move active panel based on menu visibility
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
            if (stu_panel_menu.Visible) //for background
                stu_ib_background.Location = new Point(120, 0);
            else
                stu_ib_background.Location = new Point(170, 0);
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
            logbooks = repo.GetLogsWithStudentID(studentInfo.studentID);

            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            logbooks.Sort((a, b) => //custom sorting order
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
            
            if (!int.TryParse(stu_tb_logAddWeek.Text, out int week)) //invalid week input
            {
                MessageBox.Show("Please enter a valid week number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (stu_cb_logAddDay.Text == "") //no day selected
            {
                MessageBox.Show("Please select a day.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (stu_rtb_logAdd.Text == "") //no activity input
            {
                MessageBox.Show("Please enter your activity on that day.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (EntryExists(week.ToString(), stu_cb_logAddDay.Text)) //entry exist
            {
                MessageBox.Show("Entry already exist.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    studentID = studentInfo.studentID,
                    week = week,
                    day = stu_cb_logAddDay.Text,
                    activity = stu_rtb_logAdd.Text
                };

                repo.CreateLogbook(log);

                MessageBox.Show("Log entry added successfully.");
                importLogBook();
                ToggleVisibility(stu_panel_logAdd);
                stu_tb_logAddWeek.Text = ""; //reset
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
            if (stu_lv_logView.SelectedIndices != null && stu_lv_logView.SelectedItems.Count > 0) //select from list view
            {
                ListViewItem selectedItem = stu_lv_logView.SelectedItems[0];
                stu_tb_logDltWeek.Text = selectedItem.Text;
                stu_cb_logDltDay.Text = selectedItem.SubItems[1].Text;
                stu_btn_logDlt.PerformClick(); //remove directly
            }
            else
            {
                stu_tb_logDltWeek.Text = ""; //manual input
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
                MessageBox.Show($"Entry of Week {stu_tb_logDltWeek.Text} on {stu_cb_logDltDay.Text} deleted successfully.");
                stu_tb_logDltWeek.Text = "";
                stu_cb_logAddDay.SelectedIndex = -1;
            }
            else if (EntryExists(stu_tb_logDltWeek.Text, stu_cb_logDltDay.Text)) //manual input
            {
                foreach (ListViewItem item in stu_lv_logView.Items)
                {
                    if (item.Text == stu_tb_logDltWeek.Text && item.SubItems[1].Text == stu_cb_logDltDay.Text) //find the item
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
                MessageBox.Show("Entry does not exist.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            importLogBook(); //refresh
        }

        private void stu_btn_logEditSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(stu_tb_logEditWeek.Text, out int week))
            {
                MessageBox.Show("Please enter a valid week number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (stu_cb_logEditDay.Text == "")
            {
                MessageBox.Show("Please select a day.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (EntryExists(stu_tb_logEditWeek.Text, stu_cb_logEditDay.Text))
            {
                foreach (ListViewItem item in stu_lv_logView.Items)
                {
                    if (item.Text == stu_tb_logEditWeek.Text && item.SubItems[1].Text == stu_cb_logEditDay.Text)
                    {
                        MessageBox.Show("Entry found."); // Load existing entry for editing
                        stu_btn_logEditCancel.Visible = true; //show cancel button
                        stu_btn_logEditSearch.Visible = false; //hide search button
                        ToggleEnabled(stu_tb_logEditWeek);
                        ToggleEnabled(stu_cb_logEditDay);
                        ToggleEnabled(stu_rtb_logEdit);
                        ToggleEnabled(stu_btn_logEditSave);
                        stu_rtb_logEdit.Text = item.SubItems[2].Text; // Load existing activity into edit box
                        
                        break; //exit loop after finding
                    }
                }
            }
            else
            {
                MessageBox.Show("Entry does not exist.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void stu_btn_logEditSave_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem oldRecord in stu_lv_logView.Items) //find the record to edit
            {
                if (oldRecord.Text == stu_tb_logEditWeek.Text && oldRecord.SubItems[1].Text == stu_cb_logEditDay.Text)
                {
                    if (stu_rtb_logEdit.Text == "")
                    {
                        MessageBox.Show("Activity cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    int index = stu_lv_logView.Items.IndexOf(oldRecord);
                    int logID = logbooks[index].logID;
                    repo.UpdateLogbook(logID, stu_rtb_logEdit.Text);
                    break; // Exit the loop after editing the item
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
                ListViewItem selectedItem = stu_lv_logView.SelectedItems[0]; //edit directly
                stu_tb_logEditWeek.Text = selectedItem.Text;
                stu_cb_logEditDay.Text = selectedItem.SubItems[1].Text;
                stu_rtb_logEdit.Text = selectedItem.SubItems[2].Text;
                stu_btn_logEditSearch.PerformClick();
            }
            else
            {
                stu_tb_logEditWeek.Text = ""; //manual input
                stu_cb_logEditDay.SelectedIndex = -1;
                stu_rtb_logEdit.Text = "";
            }
            
        }

        private void stu_btn_logEditExit_Click(object sender, EventArgs e)
        {
            stu_btn_logEditCancel.PerformClick();
            ToggleVisibility(stu_panel_logEdit);
        }

        private void stu_btn_logEditCancel_Click(object sender, EventArgs e)
        {
            stu_tb_logEditWeek.Text = ""; //reset
            stu_cb_logEditDay.SelectedIndex = -1;
            stu_rtb_logEdit.Text = "";
            stu_btn_logEditCancel.Visible = false;
            stu_btn_logEditSearch.Visible = true;
            ToggleEnabled(stu_tb_logEditWeek);
            ToggleEnabled(stu_cb_logEditDay);
            ToggleEnabled(stu_rtb_logEdit);
            ToggleEnabled(stu_btn_logEditSave);
        }

        //profile
        private void stu_btn_profile_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_profile);
            stu_profile_Load();

        }
        private void stu_profile_Load() //reset/load profile
        {
            stu_tb_profileName.Enabled = false;
            stu_tb_profileEmail.Enabled = false;
            stu_tb_profilePass.Enabled = false;
            stu_tb_profileContact.Enabled = false;
            
            stu_tb_profileName.Text = currentUser.name;
            stu_tb_profileEmail.Text = currentUser.email;
            stu_tb_profilePass.Text = currentUser.password;
            stu_tb_profileContact.Text = currentUser.contact;
            stu_btn_profileEdit.Visible = true;
            stu_btn_profileEditSave.Visible = false;
            stu_btn_profileEditCancel.Visible = false;
        }
        private void stu_btn_profileEdit_Click(object sender, EventArgs e)
        {
            ToggleEnabled(stu_tb_profileName); //enable editing
            ToggleEnabled(stu_tb_profileEmail);
            ToggleEnabled(stu_tb_profilePass);
            ToggleEnabled(stu_tb_profileContact);
            ToggleVisibility(stu_btn_profileEdit);
            ToggleVisibility(stu_btn_profileEditSave);
            ToggleVisibility(stu_btn_profileEditCancel);
            stu_tb_profileName.Text = currentUser.name;
            stu_tb_profileEmail.Text = currentUser.email;
            stu_tb_profilePass.Text = currentUser.password;
            stu_tb_profileContact.Text = currentUser.contact;

        }

        private void stu_btn_profileShowPass_Click(object sender, EventArgs e)
        {
            
            ToggleVisibility(stu_btn_profileShowPass);
            ToggleVisibility(stu_btn_profileHidePass);
            stu_tb_profilePass.UseSystemPasswordChar = false; //show password
        }

        private void stu_btn_profileHidePass_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_btn_profileShowPass);
            ToggleVisibility(stu_btn_profileHidePass);
            stu_tb_profilePass.UseSystemPasswordChar = true; //hide password
        }

        private void stu_btn_profileEditCancel_Click(object sender, EventArgs e)
        {
            stu_profile_Load();
        }

        private void stu_btn_profileEditSave_Click(object sender, EventArgs e)
        {
            if (stu_tb_profileName.Text == "")
                MessageBox.Show("Name cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (stu_tb_profileEmail.Text == "") 
                MessageBox.Show("Email cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (!stu_tb_profileEmail.Text.Contains("@") || !stu_tb_profileEmail.Text.Contains(".")) //basic email validation
                MessageBox.Show("Please enter a valid email.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //email already exist in database
            else if (repo.CheckRepeatingEmail(stu_tb_profileEmail.Text) != null)
                MessageBox.Show("Email already exists. Please use a different email.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (stu_tb_profilePass.Text == "")
                MessageBox.Show("Password cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (stu_tb_profileContact.Text != "" && !stu_tb_profileContact.Text.All(char.IsDigit)) //contact can be empty but must be number
                MessageBox.Show("Contact must be numeric.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                currentUser.name = stu_tb_profileName.Text;
                currentUser.email = stu_tb_profileEmail.Text;
                currentUser.password = stu_tb_profilePass.Text;
                currentUser.contact = stu_tb_profileContact.Text;
                repo.UpdateUserWithPassword(currentUser);
                MessageBox.Show("Profile updated successfully.");
                stu_profile_Load();
            }
                
        }

        //Intern Detail
        private void stu_btn_internDetail_Click(object sender, EventArgs e)
        {
            stu_lbl_internDetailCompany.Text = "N/A"; //reset
            stu_lbl_internDetailLocation.Text = "N/A";
            stu_lbl_internDetailRole.Text = "N/A";
            stu_lbl_internDetailQualification.Text = "N/A";
            stu_lbl_internDetailSalary.Text = "N/A";
            stu_lbl_internDetailStart.Text = "N/A";
            stu_lbl_internDetailDuration.Text = "N/A";
            stu_lbl_internDetailEnd.Text = "N/A";
            stu_rtb_internDetail.Text = "N/A";
            stu_rtb_internDetailStatus.Text = "Internship has not started yet.";
            TogglePanel(stu_panel_internDetail);
            if (repo.GetAcceptedApplicationWithStudentID(studentInfo.studentID) != null) //has an internship
            {
                selectedApplication = repo.GetAcceptedApplicationWithStudentID(studentInfo.studentID);
                selectedJob = repo.GetJobWithApplication(selectedApplication.applicationID);
                Company company = repo.GetCompanyWithJob(selectedJob.jobID);
                stu_lbl_internDetailCompany.Text = company.name;
                stu_lbl_internDetailLocation.Text = company.location;
                stu_lbl_internDetailRole.Text = selectedJob.name;
                stu_lbl_internDetailQualification.Text = selectedJob.qualification;
                stu_lbl_internDetailSalary.Text = selectedApplication.salary.ToString();
                stu_lbl_internDetailStart.Text = selectedApplication.startDate.ToString("yyyy-MM-dd");
                stu_lbl_internDetailDuration.Text = selectedApplication.duration.ToString();
                stu_lbl_internDetailEnd.Text = selectedApplication.startDate.AddDays(selectedApplication.duration).ToString("yyyy-MM-dd");
                stu_rtb_internDetail.Text = selectedJob.jobTask;
                //calculate progress bar
                DateTime today = DateTime.Today;
                DateTime start = selectedApplication.startDate;
                int duration = selectedApplication.duration;
                //Prevent negative progress before internship starts
                if (today < start) //havent start
                {
                    stu_pb_internDetail.Value = 0;
                }
                else //started
                {
                    int daysPassed = (today - start).Days;

                    //never exceeds 100%
                    if (daysPassed > duration)
                        daysPassed = duration;
                    //(double) is to treat the formula like a double, then convert back to int
                    int progress = (int)((double)daysPassed / duration * 100);

                    //max is 100
                    stu_pb_internDetail.Maximum = 100;
                    stu_pb_internDetail.Value = progress;
                    if (progress == 100)
                        stu_rtb_internDetailStatus.Text = "You completed your internship!";
                    else
                        stu_rtb_internDetailStatus.Text = $"Internship in progress: {progress}% completed.";
                }
            }
            else //no internship
                MessageBox.Show("You do not have an active internship yet.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        //Intern Job List
        private void stu_btn_internJobList_Click(object sender, EventArgs e) //job list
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
            jobs = repo.GetJobsWithStatus(true); //only get available jobs
            foreach (var job in jobs) 
            {
                //add all job
                Company company = repo.GetCompanyWithJob(job.jobID); //get company info
                ListViewItem item = new ListViewItem(job.jobID.ToString());
                item.SubItems.Add(company.name);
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
                { //filter qualification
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
                if (stu_tb_jobListSalary.Text != "") //filter salary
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
                        MessageBox.Show("Please enter a valid salary.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        stu_tb_jobListSalary.Text = "";
                        break;
                    }
                }
            }
        }
        private void stu_btn_jobListApplyDetailCancel_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_jobListApplyDetail);
        }

        //supporting for job application date calculation
        private bool isUpdatingDate = false;
        private void ChangeDate(string changed)
        {
            if (isUpdatingDate) return; //prevent loop
            try
            {
                isUpdatingDate = true;
                if (changed == "start" || changed == "duration") //start date or duration changed
                {
                    if (int.TryParse(stu_tb_jobListApplyDetail.Text, out int days))
                    {
                        stu_dtp_jobListApplyDetailEnd.Value = stu_dtp_jobListApplyDetailStart.Value.AddDays(days); //calculate end date
                    }
                    else//empty or invalid
                    {
                        MessageBox.Show("Please enter a valid number of days.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        stu_tb_jobListApplyDetail.Text = "";
                    }
                }
                else //end date changed
                {
                    if (int.TryParse(stu_tb_jobListApplyDetail.Text, out int days))
                    {
                        stu_dtp_jobListApplyDetailStart.Value = stu_dtp_jobListApplyDetailStart.Value.Subtract((TimeSpan.FromDays(days))); //calculate start date
                    }
                    else//empty or invalid
                    {
                        MessageBox.Show("Please enter a valid number of days.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        stu_dtp_jobListApplyDetailEnd.Value = stu_dtp_jobListApplyDetailStart.Value; //initialize end date
                        stu_tb_jobListApplyDetail.Text = "";
                    }
                }
            }
            finally
            {
                isUpdatingDate = false; //always reset to prevent loop
            }
        }
        private void stu_dtp_jobListApplyDetailStart_ValueChanged(object sender, EventArgs e)
        {
            ChangeDate("start"); //run when start date changed
        }

        private void stu_tb_jobListApplyDetail_TextChanged(object sender, EventArgs e)
        {
            if (stu_tb_jobListApplyDetail.Text == "") return; //skip if empty, won't run when initialize
            ChangeDate("duration"); //run when start date duration changed
        }

        private void stu_dtp_jobListApplyDetailEnd_ValueChanged(object sender, EventArgs e)
        {
            //won't run when initialize
            if (stu_dtp_jobListApplyDetailEnd.Value != stu_dtp_jobListApplyDetailStart.Value) 
                ChangeDate("end"); //run when end date changed

        }

        private void stu_btn_jobListApplyDetailApply_Click(object sender, EventArgs e)
        {
            Company company = repo.GetCompanyWithJob(selectedJobForJobList.jobID);
            if (stu_tb_jobListApplyDetail.Text == "") //duration empty
            {
                MessageBox.Show("Please enter duration.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (int.TryParse(stu_tb_jobListApplyDetail.Text, out int days) && (days < 60)) //duration less than 60 days
            {
                MessageBox.Show("Duration must be at least 60 days.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrEmpty(stu_rtb_jobListApplyDetail.Text)) //no reason input
            {
                MessageBox.Show("Please enter your reason for application.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {//submit and initialize
                ApplicationForm application = new ApplicationForm()
                {
                    applicationID = 0, //it will auto generated
                    studentID = studentInfo.studentID,
                    jobID = selectedJobForJobList.jobID,
                    status = "Pending", //to be filled by company
                    details = stu_rtb_jobListApplyDetail.Text,
                    startDate = stu_dtp_jobListApplyDetailStart.Value,
                    duration = days,
                    salary = 0, //to be filled by company
                    userResponse = "N/A" //to be filled by student when company accepted the application
                };
                repo.CreateApplication(application);
                MessageBox.Show("Application submitted successfully.");
                ToggleVisibility(stu_panel_jobListApplyDetail);
                ToggleVisibility(stu_panel_jobListInfo); //back to joblist
                isUpdatingDate = true; //Prevent triggering ChangeDate during reset
                stu_tb_jobListApplyDetail.Text = "";
                stu_rtb_jobListApplyDetail.Text = "";
                stu_dtp_jobListApplyDetailStart.Value = DateTime.Now;
                stu_dtp_jobListApplyDetailEnd.Value = DateTime.Now;
                isUpdatingDate = false; //Reset the flag
            }
        }

        private void stu_btn_jobListInfoApply_Click(object sender, EventArgs e) //apply for job
        {
            Company company = repo.GetCompanyWithJob(selectedJobForJobList.jobID);
            stu_lbl_jobListApplyCompany.Text = company.name;
            stu_lbl_jobListApplyRole.Text = selectedJobForJobList.name;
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
            applications = repo.GetApplicationsWithStudentID(studentInfo.studentID); //get all applications
            jobs = repo.GetAllAppliedJobByStudentID(studentInfo.studentID);
            
            Company company = new Company();

            string[] status = { "Accepted", "Pending", "Rejected" }; //custom sorting order
            applications.Sort((a, b) => 
            {
                int statusA = Array.IndexOf(status, a.status);
                int statusB = Array.IndexOf(status, b.status);
                return statusA.CompareTo(statusB);
            });

            foreach (var app in applications) 
            {
                foreach (var job in jobs)
                {
                    if (job.jobID == app.jobID)
                    {
                        company = repo.GetCompanyWithJob(job.jobID);
                        //add info
                        ListViewItem item = new ListViewItem(app.applicationID.ToString());
                        item.SubItems.Add(company.name);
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
            }
        }
        private void stu_btn_internStatus_Click(object sender, EventArgs e)
        {
            TogglePanel(stu_panel_applications);
            stu_cb_applicationsStatus.SelectedIndex = 0;
            importApplications();
            

        }
        private void stu_cb_applicationsStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            importApplications();
        }

        private void stu_btn_applicationsInfo_Click(object sender, EventArgs e)
        {
            if (stu_lv_applications.SelectedItems != null && stu_lv_applications.SelectedItems.Count > 0) //select from list view
            {
                int index = stu_lv_applications.SelectedItems[0].Index; //get selected application
                int applicationID = applications[index].applicationID;
                selectedApplication = repo.GetApplicationWithAppID(applicationID);
                selectedJob = repo.GetJobWithApplication(applicationID);
                Company company = repo.GetCompanyWithJob(selectedJob.jobID);
                stu_lbl_applicationsInfoCompany.Text = company.name; //load info
                stu_lbl_applicationsInfoRole.Text = selectedJob.name;
                stu_lbl_applicationsInfoStatus.Text = selectedApplication.status;
                stu_lbl_applicationsInfoSalary.Text = selectedApplication.salary.ToString();
                stu_lbl_applicationsInfoStart.Text = selectedApplication.startDate.ToString("yyyy-MM-dd");
                stu_lbl_applicationsInfoDuration.Text = selectedApplication.duration.ToString();
                stu_lbl_applicationsInfoEnd.Text = selectedApplication.startDate.AddDays(selectedApplication.duration).ToString("yyyy-MM-dd");
                stu_lbl_applicationsInfoResponse.Text = selectedApplication.userResponse;
                stu_rtb_applicationsInfo.Text = selectedJob.jobTask;

                if (stu_lbl_applicationsInfoResponse.Text == "Accepted")//cant delete application that user has accepted
                    stu_btn_applicationsInfoDelete.Enabled = false;
                if (stu_lbl_applicationsInfoStatus.Text == "Accepted" && stu_lbl_applicationsInfoResponse.Text != "Accepted")
                    stu_btn_applicationsInfoAccept.Enabled = true; //avoid user reapplying accepted application

                if (repo.GetAcceptedApplicationWithStudentID(studentInfo.studentID) != null)
                    stu_btn_applicationsInfoAccept.Enabled = false;

                ToggleVisibility(stu_panel_applicationsInfo);
            }
            else
            {
                MessageBox.Show("Please select an application to view details.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                repo.DeleteApplication(selectedApplication.applicationID);
                MessageBox.Show("Application deleted successfully.");
                importApplications();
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
                repo.GetStudentAcceptApplication(selectedApplication.applicationID);
                MessageBox.Show("Application accepted successfully, congrats!");
                importApplications();
                ToggleVisibility(stu_panel_applicationsInfo);
                //accept record from db
            }
        }
        private void stu_cb_jobListRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            importJobsToJobList(); //filter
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
            stu_cb_evaluationSV.Items.Clear();
            stu_lbl_evaluationMarks.Text = "N/A";
            if (studentInfo.supervisorID == 0) //no sv
                stu_rtb_evaluation.Text = "You don't have an assigned supervisor yet. Please wait or contact your supervisor/lecturer.";
            else //has sv 
            { 
                stu_rtb_evaluation.Text = "Your supervisor has not evaluated you yet.";
                if (repo.GetStudentSupervisor(studentInfo.studentID).Count != 0) //user have sv
                {
                    foreach (Supervisor sv in repo.GetSupervisors()) //get all sv
                    {

                        if (sv.supervisorID == studentInfo.supervisorID) //match sv
                        {
                            foreach (User u in repo.GetUsers()) //get all users
                            {
                                if (sv.userID == u.userID) //match user
                                {
                                    stu_cb_evaluationSV.Text = u.name; //if got supervisor
                                    if (repo.GetEvaluationWithStudentIDAndSVID(studentInfo.studentID, repo.GetSupervisorWithUserID(repo.GetUserWithName(u.name).userID).supervisorID) != null) //get evaluation
                                    {
                                        Evaluation selectedEvaluation = repo.GetEvaluationWithStudentIDAndSVID(studentInfo.studentID, repo.GetSupervisorWithUserID(repo.GetUserWithName(u.name).userID).supervisorID);
                                        stu_lbl_evaluationMarks.Text = selectedEvaluation.marks.ToString();
                                        stu_rtb_evaluation.Text = selectedEvaluation.feedback;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    importEvaluationSupervisor(); //check for multiple evaluations
                }
            }
        }

        private void importEvaluationSupervisor() //for multiple evaluations
        {
            if (repo.GetEvaluationsWithStudentID(studentInfo.studentID).Count > 1)
            {
                stu_cb_evaluationSV.Items.Clear();

                Evaluation selectedEvaluation = repo.GetEvaluationWithStudentIDAndSVID(studentInfo.studentID, repo.GetSupervisorWithUserID(repo.GetUserWithName(stu_cb_evaluationSV.Text).userID).supervisorID);
                stu_lbl_evaluationMarks.Text = selectedEvaluation.marks.ToString();
                stu_rtb_evaluation.Text = selectedEvaluation.feedback;
                foreach (var evaluation in repo.GetEvaluationsWithStudentID(studentInfo.studentID))
                {
                    stu_cb_evaluationSV.Enabled = true;
                    stu_cb_evaluationSV.Items.Add(repo.GetUser((repo.GetSupervisor(evaluation.supervisorID).userID)).name.ToString());
                }
            }
        }

        private void stu_cb_evaluationSV_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true; // Block all key input because using dropdown list will return error
        }
        private void StudentForm_Load(object sender, EventArgs e)
        {
            stu_cb_evaluationSV.KeyPress += stu_cb_evaluationSV_KeyPress; //attach event handler
        }
        private void stu_cb_evaluationSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (studentInfo.supervisorID != 0) //the user have multiple evaluations due to admin manually changing it (like sv retiring or different)
            {

                Evaluation selectedEvaluation = repo.GetEvaluationWithStudentIDAndSVID(studentInfo.studentID, repo.GetSupervisorWithUserID(repo.GetUserWithName(stu_cb_evaluationSV.Text).userID).supervisorID);
                stu_lbl_evaluationMarks.Text = selectedEvaluation.marks.ToString();
                stu_rtb_evaluation.Text = selectedEvaluation.feedback;
            }
        }
        private void stu_btn_jobListInfo_Click(object sender, EventArgs e)
        {
            if (stu_lv_jobList.SelectedItems != null && stu_lv_jobList.SelectedItems.Count > 0)
            {
                stu_btn_jobListInfoApply.Enabled = true; //initialize
                selectedJobForJobList = repo.GetJob(int.Parse(stu_lv_jobList.SelectedItems[0].Text));
                Company company = repo.GetCompanyWithJob(selectedJobForJobList.jobID);
                stu_lbl_jobListInfoCompany.Text = company.name;
                stu_lbl_jobListInfoRole.Text = selectedJobForJobList.name;
                stu_lbl_jobListInfoQualification.Text = selectedJobForJobList.qualification;
                stu_lbl_jobListInfoLocation.Text = company.location;
                stu_lbl_jobListInfoMinSalary.Text = selectedJobForJobList.startSalary.ToString();
                stu_lbl_jobListInfoMaxSalary.Text = selectedJobForJobList.endSalary.ToString();
                stu_rtb_jobListInfo.Text = selectedJobForJobList.jobTask;
                ToggleVisibility(stu_panel_jobListInfo);
                if (repo.GetAcceptedApplicationWithStudentID(studentInfo.studentID) != null) //check if already have internship
                {
                    stu_btn_jobListInfoApply.Enabled = false; //already have a job
                    MessageBox.Show("You have an internship!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    foreach (var app in repo.GetApplicationsWithStudentID(studentInfo.studentID)) //no job yet, check if applied or not
                    {
                        if (app.jobID == selectedJobForJobList.jobID) //already applied
                        {
                            MessageBox.Show("You have already applied for this internship!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            stu_btn_jobListInfoApply.Enabled = false; 
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a job listing to view details.","Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        private void stu_btn_exit_Click(object sender, EventArgs e) //logout
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // go back to HomeForm()
                HomeForm loginForm = new HomeForm();
                loginForm.Show();
                // close the current form
                this.Close();
            }
        }

        private void stu_tb_logAddWeek_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                stu_cb_logAddDay.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void stu_cb_logAddDay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                stu_rtb_logAdd.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void stu_tb_logDltWeek_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                stu_cb_logDltDay.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void stu_cb_logDltDay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                stu_btn_logDlt.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void stu_tb_logEditWeek_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                stu_cb_logEditDay.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void stu_cb_logEditDay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                stu_btn_logEditSearch.PerformClick();
                stu_rtb_logEdit.Focus();
                e.SuppressKeyPress = true;
            }
        }

    }
}
