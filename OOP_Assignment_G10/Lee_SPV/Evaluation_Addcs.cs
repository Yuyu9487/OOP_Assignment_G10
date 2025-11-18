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


namespace OOP_Assignment_G10.Lee_SPV
{
    public partial class Evaluation_Addcs : Form
    {

        private Repository repo = new Repository();
        public Evaluation_Addcs()
        {
            InitializeComponent();
        }


        
        private void Reset()
        {
            SPV_Feedback.Text = "";
            SPV_Marks.Text = "";
            SPV_studentID.Text = "";
            SPV_stuName.Text = "";
        }


        private void SPV2_Save_Click(object sender, EventArgs e)
        {
            if(SPV_Feedback.Text == "" ||
               SPV_Marks.Text == "" ||
               SPV_studentID.Text == "" ||
               SPV_stuName.Text == "")
            {
                MessageBox.Show("Fill all the blank");

                if (!int.TryParse(SPV_Marks.Text, out int hi)) //if not text
                {
                    MessageBox.Show("enter charactre");
                    return;
                }

               






            }
            else
            {
                Evaluation ev_add = new Evaluation();

                ev_add.feedback = SPV_Feedback.Text;
                ev_add.marks = Convert.ToInt32(int.Parse(SPV_Marks.Text));
                ev_add.studentID = Convert.ToInt32(SPV_studentID.Text);
                ev_add.supervisorID = Convert.ToInt32(SPV_studentID);


     
        

                 repo.CreateEvaluation(ev_add);


                MessageBox.Show("Added successfully");
                                
            }
           

        }

        private void SPV2_exit_Click(object sender, EventArgs e)
        {

        }


        private void save()
        {
            Evaluation save_eva = new Evaluation()
            {
                feedback = SPV_Feedback.Text.ToString(),
                marks = int.Parse(SPV_Marks.Text)
            }; 
       
            

        }

        
    }
}






















