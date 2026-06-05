using System;
using System.Windows.Forms;
using Project_CP;

namespace MedicalAnalysisApp
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate input fields
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||  // Name field
                string.IsNullOrWhiteSpace(comboBox1.Text) || // Gender field
                string.IsNullOrWhiteSpace(textBox2.Text) ||  // Date of Birth field
                string.IsNullOrWhiteSpace(textBox3.Text) ||  // Systolic Pressure field
                string.IsNullOrWhiteSpace(textBox4.Text))    // Diastolic Pressure field
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Parse inputs
                string name = textBox1.Text;               // Name
                string gender = comboBox1.Text;           // Gender
                DateTime dateOfBirth = DateTime.Parse(textBox2.Text); // Date of Birth
                int systolicPressure = int.Parse(textBox3.Text);      // Systolic Pressure
                int diastolicPressure = int.Parse(textBox4.Text);     // Diastolic Pressure

                // Use or save the input data
                string message = $"Name: {name}\n" +
                                 $"Gender: {gender}\n" +
                                 $"Date of Birth: {dateOfBirth:MM/dd/yyyy}\n" +
                                 $"Systolic Pressure: {systolicPressure}\n" +
                                 $"Diastolic Pressure: {diastolicPressure}";

                // Show success message with input data
                MessageBox.Show($"Details captured successfully:\n\n{message}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Close the form after submission
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Invalid input format: {ex.Message}\n\n" +
                                "Ensure that:\n" +
                                "- Date of Birth is in MM/DD/YYYY format\n" +
                                "- Systolic and Diastolic Pressure are numbers.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
