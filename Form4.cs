using System;
using System.Windows.Forms;


namespace MedicalAnalysisApp
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check for empty fields
            if (string.IsNullOrWhiteSpace(textBox1.Text) || // Name field
                string.IsNullOrWhiteSpace(comboBox1.Text) || // Gender field
                string.IsNullOrWhiteSpace(textBox2.Text) || // Date of Birth field
                string.IsNullOrWhiteSpace(textBox3.Text) || // Resting Heart Rate field
                string.IsNullOrWhiteSpace(textBox4.Text) || // Heart Rate field
                string.IsNullOrWhiteSpace(comboBox2.Text) || // Device Used field
                string.IsNullOrWhiteSpace(comboBox3.Text))   // Volume field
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
                int restingHeartRate = int.Parse(textBox3.Text);      // Resting Heart Rate
                int heartRate = int.Parse(textBox4.Text);             // Heart Rate
                string deviceUsed = comboBox2.Text;                    // Device Used
                string volume = comboBox3.Text;                        // Volume

                // Create a message with the captured details
                string message = $"Name: {name}\n" +
                                 $"Gender: {gender}\n" +
                                 $"Date of Birth: {dateOfBirth:MM/dd/yyyy}\n" +
                                 $"Resting Heart Rate: {restingHeartRate}\n" +
                                 $"Heart Rate: {heartRate}\n" +
                                 $"Device Used: {deviceUsed}\n" +
                                 $"Volume: {volume}";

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
                                "- Resting Heart Rate and Heart Rate are numbers.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
