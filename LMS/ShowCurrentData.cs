using LearningManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Windows.Markup;

namespace LearningManagementSystem.LMS
{
    public partial class ShowCurrentDataUI : UserControl
    {

        public ShowCurrentDataUI()
        {
            InitializeComponent();
        }

        private void ShowCurrentDataUI_Load(object sender, EventArgs e)
        {
            GridCurrentStudents.DataSource = Data.students;
        }

        public void DeleteSelectedRow()
        {
            if (GridCurrentStudents.CurrentRow == null)
                return;

            //get row info to confirm deleting
            var selectedStudentFirstName = GridCurrentStudents.CurrentRow.Cells[5].Value.ToString();
            var selectedStudentLastName = GridCurrentStudents.CurrentRow.Cells[6].Value.ToString();
            
            //show warning and get input
            var result = MessageBox.Show($"Are you sure you would like to delete {selectedStudentFirstName} {selectedStudentLastName}?", "Warning!", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;

            Data.students.RemoveAt(GridCurrentStudents.CurrentRow.Index);
            GridCurrentStudents.DataSource = null;
            GridCurrentStudents.DataSource = Data.students;
        }

        // public so it can be accessed by different parts of the program and save the entire grid
        public void SaveGridToFile(string filePath)
        {
            //stream writer will do the writing and using to auto dispose
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // headers that identify the variables 
                for (int i = 0; i < GridCurrentStudents.Columns.Count; i++)
                {
                    if (i > 0) writer.Write("\t");
                    writer.Write(GridCurrentStudents.Columns[i].HeaderText);
                }
                writer.WriteLine();

                // rows with the actual student data
                foreach (DataGridViewRow row in GridCurrentStudents.Rows)
                {
                    if (row.IsNewRow) continue;

                    for (int i = 0; i < GridCurrentStudents.Columns.Count; i++)
                    {
                        if (i > 0) writer.Write("\t");
                        var cellValue = row.Cells[i].Value?.ToString() ?? "";
                        writer.Write(cellValue);
                    }
                    //if anyone needs to append extra space to not write over
                    writer.WriteLine();
                }
            }
        }

        // public so it can be accessed by different parts of the program and save only the selected row
        public void SaveRowToFile(string filePath)
        {
            //makes sure no empty text is saved
            if(GridCurrentStudents.CurrentRow == null)
            {
                MessageBox.Show("No row selected.");
                return;
            }

            var row = GridCurrentStudents.CurrentRow;
            StringBuilder sbRows = new StringBuilder();

            for(int i = 0; i < GridCurrentStudents.ColumnCount; i++)
            {
                sbRows.Append(row.Cells[i].Value?.ToString() + "\t");
            }

            //stream writer will do the writing and using to auto dispose
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(sbRows.ToString());
            }
        }








    }
}
