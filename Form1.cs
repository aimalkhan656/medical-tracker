using Project_CP;
using System;
using System.Windows.Forms;

namespace MedicalAnalysisApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Ensure an option is selected
            string selectedOption = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedOption))
            {
                MessageBox.Show("Please select an analysis type.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Navigate to the appropriate form
            if (selectedOption == "Blood Pressure")
            {
                Form5 bloodPressureForm = new Form5();
                bloodPressureForm.Show();
            }
            else if (selectedOption == "Cholesterol Level")
            {
                Form3 cholesterolForm = new Form3();
                cholesterolForm.Show();
            }
            else if (selectedOption == "Heart")
            {
                Form4 heartForm = new Form4();
                heartForm.Show();
            }

            // Optionally hide the current form
            this.Hide();
        }
    }
}
