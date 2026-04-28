using System;
using System.Windows.Forms;

namespace HomeAffairsApp
{
    public partial class Form1 : Form
    {
        // Declare the profile at the class level so both buttons can access it if needed
        private CitizenProfile currentProfile;

        public Form1()
        {
            InitializeComponent();
            // Clear default label text
            lblValidationResult.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Label click intentionally left blank. Prevents designer event error when clicked.
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            // Create the object reading from the user inputs
            currentProfile = new CitizenProfile(
                txtName.Text,
                txtID.Text,
                cmbCitizenship.Text
            );

            // Display the validation result in the results area (Label)
            lblValidationResult.Text = currentProfile.ValidateID();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Ensure the profile exists (in case they clicked Generate before Validate)
            if (currentProfile == null)
            {
                currentProfile = new CitizenProfile(txtName.Text, txtID.Text, cmbCitizenship.Text);
            }

            // Produce formatted profile summary exactly as requested
            string summary = "==== DIGITAL CITIZEN SUMMARY ====\r\n";
            summary += "Name: " + currentProfile.FullName + "\r\n";
            summary += "ID Number: " + currentProfile.IDNumber + "\r\n";
            summary += "Age: " + currentProfile.Age + "\r\n";
            summary += "Citizenship: " + currentProfile.CitizenshipStatus + "\r\n";
            summary += "Validation: " + currentProfile.ValidateID() + "\r\n";
            summary += "Processed at: Home Affairs Digital Desk\r\n";
            summary += "Timestamp: " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            // Display in the multiline textbox
            txtOutput.Text = summary;
        }
    }
}