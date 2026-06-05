using System;
using System.Windows.Forms;


namespace Project_CP
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check for empty fields
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||  // Name field
                string.IsNullOrWhiteSpace(comboBox1.Text) || // Gender field
                string.IsNullOrWhiteSpace(textBox2.Text) ||  // Date of Birth field
                string.IsNullOrWhiteSpace(textBox3.Text) ||  // Total Cholesterol field
                string.IsNullOrWhiteSpace(textBox4.Text) ||  // HDL field
                string.IsNullOrWhiteSpace(textBox5.Text))    // LDL field
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Parse input values
                string name = textBox1.Text;               // Name
                string gender = comboBox1.Text;           // Gender
                DateTime dateOfBirth = DateTime.Parse(textBox2.Text); // Date of Birth
                int totalCholesterol = int.Parse(textBox3.Text);      // Total Cholesterol
                int hdl = int.Parse(textBox4.Text);                   // HDL
                int ldl = int.Parse(textBox5.Text);                   // LDL

                // Create a message with the captured details
                string message = $"Name: {name}\n" +
                                 $"Gender: {gender}\n" +
                                 $"Date of Birth: {dateOfBirth:MM/dd/yyyy}\n" +
                                 $"Total Cholesterol: {totalCholesterol}\n" +
                                 $"HDL: {hdl}\n" +
                                 $"LDL: {ldl}";

                // Display the message
                MessageBox.Show($"Details captured successfully:\n\n{message}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Close the form after successful entry
            }
            catch (FormatException ex)
            {
                // Show error if input format is incorrect
                MessageBox.Show($"Invalid input format: {ex.Message}\n\n" +
                                "Ensure that:\n" +
                                "- Date of Birth is in MM/DD/YYYY format\n" +
                                "- Total Cholesterol, HDL, and LDL are numbers.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
