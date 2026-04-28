using System;

namespace HomeAffairsApp
{
    public class CitizenProfile
    {
        // Properties
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }
        public string CitizenshipStatus { get; set; }

        // Constructor
        public CitizenProfile(string name, string idNumber, string citizenshipStatus)
        {
            FullName = name;
            IDNumber = idNumber;
            CitizenshipStatus = citizenshipStatus;
            CalculateAge();
        }

        // Age Calculation Method
        private void CalculateAge()
        {
            if (!string.IsNullOrEmpty(IDNumber) && IDNumber.Length >= 6)
            {
                // Extract the first two digits (YY)
                string yearStr = IDNumber.Substring(0, 2);
                if (int.TryParse(yearStr, out int yearPart))
                {
                    // Determine century: If the year part is greater than the current year's last two digits, 
                    // it's likely 1900s, otherwise 2000s.
                    int currentYear = DateTime.Now.Year;
                    int currentCenturyShort = currentYear % 100;

                    int birthYear = (yearPart > currentCenturyShort) ? 1900 + yearPart : 2000 + yearPart;
                    Age = currentYear - birthYear;
                }
            }
        }

        // ValidateID Method
        public string ValidateID()
        {
            // 1. Ensure exactly 13 digits
            // 2. Verify fully numeric
            if (!string.IsNullOrEmpty(IDNumber) && IDNumber.Length == 13 && long.TryParse(IDNumber, out _))
            {
                // 3. Uses calculated age as part of validation criteria message
                return "Valid ID. Citizen is " + Age + " years old.";
            }

            return "Invalid ID. Must be 13 numeric digits.";
        }
    }
}