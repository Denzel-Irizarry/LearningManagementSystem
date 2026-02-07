using LearningManagementSystem.LMS;
using LearningManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;

namespace LearningManagementSystem
{
    public partial class LMSPage : Form
    {
        //instantiate UI Panels ctls
        private AddStudentUI addStudentPanel;
        private ShowCurrentDataUI showCurrentDataPanel;
        public UpdateStudent updateCurrentStudent;
         
        public LMSPage()
        {
            InitializeComponent();
            this.CenterToScreen();
            
            //instantiate on load
            showCurrentDataPanel = new ShowCurrentDataUI();
            LoginPanel(showCurrentDataPanel);

        }
        private void toolDeleteStdnt_Click(object sender, EventArgs e)
        {
            showCurrentDataPanel.DeleteSelectedRow();
        }
        public void AddStudentPanel_StudentSubmitted(object sender, EventArgs e)
        {
            showCurrentDataPanel = new ShowCurrentDataUI();
            LoginPanel(showCurrentDataPanel);
        }
        private void toolAddStdnt_Click(object sender, EventArgs e)
        {
            // instantiate the add student
            addStudentPanel= new AddStudentUI();
            LoginPanel(addStudentPanel);

            //listening for when an event handler fires one toward it
            addStudentPanel.studentSubmitted += AddStudentPanel_StudentSubmitted;
        }


        //used to update what panel is being displayed in the current
        private void LoginPanel(UserControl Control)
        {
            LMSPageDisplay.Controls.Clear();
            Control.Dock = DockStyle.Fill;
            LMSPageDisplay.Controls.Add(Control);
        }
       
       private void saveEntireGrid_Click_1(object sender, EventArgs e)
        {
            try
            {
                //this will prompt the user to use the file explorer using will auto dispose
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    //filter will make it so that they use a text file
                    saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    //placeholder text for user to change the file name
                    saveFileDialog.FileName = "Untitled.txt";

                    //if yes will fire an event to showcurrentData.cs
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        showCurrentDataPanel.SaveGridToFile(saveFileDialog.FileName);
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}", "ERROR");
            }

        }

        private void saveSelectedStudent_Click(object sender, EventArgs e)
        {
            try
            {
                //save file dialog will open file explorer
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    //filter will make it so that they use a text file
                    saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    //placeholder text for user to change the file name
                    saveFileDialog.FileName = "Untitled.txt";

                    if(saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        showCurrentDataPanel.SaveRowToFile(saveFileDialog.FileName);
                    }

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"ERROR: {ex.Message}");
            }
            
        }

        
        private void toolUpdateStdnt_Click(object sender, EventArgs e)
        {
            //showCurrentDataPanel.
            updateCurrentStudent = new UpdateStudent();
            LoginPanel(updateCurrentStudent);

            //final step to reshow the panel
            //LoginPanel(showCurrentDataPanel);
        }

        /*private void toolRefresh_click(object sender, EventArgs e)
         * {
         * updateCurrentStudent = new UpdateStudent();
         * LoginPanel(updateCurrentStudent);
         * }
         */
    }
}
