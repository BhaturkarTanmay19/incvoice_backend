namespace Invoice_Application.Model
{
    public class ClientModel
    {
            public string patientId { get; set; }
            public string patientName { get; set; }
            public int age { get; set; }
            public string gender { get; set; }
            public string dateOfBirth { get; set; }
            public string contactNumber { get; set; }
            public string email { get; set; }
            public string address { get; set; }
            public string city { get; set; }
            public string postalCode { get; set; }
            public string insuranceProvider { get; set; }
            public string insurancePolicyNumber { get; set; }
            public string medicalHistory { get; set; }
            public string allergies { get; set; }
            public string emergencyContactName { get; set; }
            public long emergencyContactNumber { get; set; }
            public string registrationDate { get; set; }
            public string status { get; set; }/*: 'Active' | 'Inactive' | 'Archived';*/
    }
}
