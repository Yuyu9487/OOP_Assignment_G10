using System;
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
        public StudentForm()
        {
            InitializeComponent();
        }

        private void ToggleVisibility(Control component)
        {
            component.Visible = !component.Visible; //Toggle visibility of component
        }

        private void ToggleEnabled(Control component)
        {
            component.Enabled = !component.Enabled; //Toggle enabled of component
        }
        private void stu_btn_hideMenu_Click(object sender, EventArgs e)
        {
            stu_panel_menu.Hide();
            stu_panel_internSub.Hide();
        }

        private void stu_btn_showMenu_Click(object sender, EventArgs e)
        {
            stu_panel_menu.Show();
        }

        private void stu_btn_internMain_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_internSub);
        }

        private void stu_btn_log_Click(object sender, EventArgs e)
        {
            ToggleVisibility(stu_panel_logMain);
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
                    oldRecord.Remove();
                    break; // Exit the loop after removing the item
                }
            }
            ListViewItem item = new ListViewItem(stu_tb_logEditWeek.Text.ToString());
            item.SubItems.Add(stu_cb_logEditDay.Text);
            item.SubItems.Add(stu_rtb_logEdit.Text);
            stu_lv_logView.Items.Add(item);
            SortLogbook();
            MessageBox.Show("Log entry edited successfully.");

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
    }
}
