using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
        string name = "Kwx";
        string email = "kawwenxuan@gmail.com";
        string password = "pass123";
        string contact = "0178184238";
        public StudentForm()
        {
            InitializeComponent();
            stu_panel_logMain.Location = new Point(120, 0);
            stu_panel_profile.Location = new Point(120, 0);
            
        }

        private void ToggleVisibility(Control component)
        {
            component.Visible = !component.Visible; //Toggle visibility of component
        }

        private void ToggleEnabled(Control component)
        {
            component.Enabled = !component.Enabled; //Toggle enabled of component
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
                stu_cb_logAddDay.Text = "";
                stu_rtb_logAdd.Text = "";
            }
        }
        private void SortLogbook()
        {
            string[] days = {"Monday","Tuesday","Wednesday","Thursday","Friday","Saturday","Sunday"};
            //reset first, because by default it sorts by alphabetical order, make like 1, 10 instead of 1, 2
            stu_lv_logView.Sorting = SortOrder.None; 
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
        }


        private void stu_btn_logAddExit_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logAdd);
        }

        private void stu_btn_logAdd_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logAdd);
        }

        private void stu_btn_logRemove_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logDlt);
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
                stu_cb_logDltDay.Text = "";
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
                    oldRecord.SubItems[2].Text = stu_rtb_logEdit.Text;
                    break; // Exit the loop after removing the item
                }
            }
            SortLogbook();
            MessageBox.Show("Log entry edited successfully.");

            //reset every thing
            ToggleVisibility(stu_panel_logEdit);
            stu_tb_logEditWeek.Text = "";
            stu_cb_logEditDay.Text = "";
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
            stu_tb_logEditWeek.Text = "";
        }

        private void stu_btn_logEditExit_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logEdit);
        }

        private void stu_btn_logEditCancel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Edit cancelled.");
            ToggleVisibility(stu_btn_logEditCancel);
            ToggleVisibility(stu_btn_logEditSearch);
            ToggleEnabled(stu_tb_logEditWeek);
            ToggleEnabled(stu_cb_logEditDay);
            ToggleEnabled(stu_rtb_logEdit);
            ToggleEnabled(stu_btn_logEditSave);
            stu_tb_logEditWeek.Text = "";
            stu_cb_logEditDay.Text = "";
            stu_rtb_logEdit.Text = "";
        }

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
    }
}
