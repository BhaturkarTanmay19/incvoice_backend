using Invoice_Application.Model;
using Invoice_Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Invoice_Application.ClientDBO
{
    public class ClientDBOClass
    {
        /*private readonly AppDbContext _dbContext;

        public ClientDBOClass(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
*/
        public bool AddClientToDB(ClientModel model)
        {
            AppDbContext _dbContext = new AppDbContext();
            try
            {
                var clientData = new InvoiceClientDatum
                {
                    PatientId = model.patientId,
                    PatientName = model.patientName,
                    Age = model.age,
                    Gender = model.gender,
                    DateOfBirth = DateOnly.Parse(model.dateOfBirth),
                    ContactNumber = model.contactNumber,
                    Email = model.email,
                    Address = model.address,
                    City = model.city,
                    PostalCode = model.postalCode,
                    InsuranceProvider = model.insuranceProvider,
                    InsurancePolicyNumber = model.insurancePolicyNumber,
                    MedicalHistory = model.medicalHistory,
                    Allergies = model.allergies,
                    EmergencyContactName = model.emergencyContactName,
                    EmergencyContactNumber = model.emergencyContactNumber,
                    RegistrationDate = DateOnly.Parse(model.registrationDate),
                    Status = model.status
                };

                _dbContext.InvoiceClientData.Add(clientData);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public List<ClientModel> GetClientListFromDB()
        {
            AppDbContext _dbContext = new AppDbContext();
            try
            {
                var details = _dbContext.InvoiceClientData.ToList();
                var clientList = new List<ClientModel>();
                foreach (var model in details)
                {
                    var client = new ClientModel
                    {
                        patientId = model.PatientId ?? string.Empty,
                        patientName = model.PatientName ?? string.Empty,
                        age = model.Age ?? 0,
                        gender = model.Gender ?? string.Empty,
                        dateOfBirth = model.DateOfBirth?.ToString("yyyy-MM-dd"),
                        contactNumber = model.ContactNumber ?? string.Empty,
                        email = model.Email ?? string.Empty,
                        address = model.Address ?? string.Empty,
                        city = model.City ?? string.Empty,
                        postalCode = model.PostalCode ?? string.Empty,
                        insuranceProvider = model.InsuranceProvider ?? string.Empty,
                        insurancePolicyNumber = model.InsurancePolicyNumber ?? string.Empty,
                        medicalHistory = model.MedicalHistory ?? string.Empty,
                        allergies = model.Allergies ?? string.Empty,
                        emergencyContactName = model.EmergencyContactName ?? string.Empty,
                        emergencyContactNumber = model.EmergencyContactNumber ?? 0,
                        registrationDate = model.RegistrationDate?.ToString("yyyy-MM-dd"),
                        status = model.Status ?? string.Empty

                    };
                    clientList.Add(client);
                }
                return clientList;
            }
            catch (Exception ex)
            {
                return new List<ClientModel>();
            }

        }
        
        public bool UpdateClientInDB(string id, ClientModel model)
        {
            AppDbContext _dbContext = new AppDbContext();
            try
            {
                var getExistingClient = _dbContext.InvoiceClientData.FirstOrDefault(c => c.PatientId == id);
                if(getExistingClient != null)
                {
                    getExistingClient.PatientName = model.patientName;  
                    getExistingClient.Age = model.age;
                    getExistingClient.Gender = model.gender;
                    getExistingClient.DateOfBirth = DateOnly.Parse(model.dateOfBirth);
                    getExistingClient.ContactNumber = model.contactNumber;
                    getExistingClient.Email = model.email;
                    getExistingClient.Address = model.address;
                    getExistingClient.City = model.city;
                    getExistingClient.PostalCode = model.postalCode;
                    getExistingClient.InsuranceProvider = model.insuranceProvider;
                    getExistingClient.InsurancePolicyNumber = model.insurancePolicyNumber;
                    getExistingClient.MedicalHistory = model.medicalHistory;
                    getExistingClient.Allergies = model.allergies;
                    getExistingClient.EmergencyContactName = model.emergencyContactName;
                    getExistingClient.EmergencyContactNumber = model.emergencyContactNumber;
                    getExistingClient.Allergies = model.allergies;
                    getExistingClient.RegistrationDate = DateOnly.Parse(model.registrationDate);
                    getExistingClient.Status = model.status;    
                    _dbContext.SaveChanges();
                }
                else
                {
                    return false;
                }
                    return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteClientFromDB(string id)
        {
            AppDbContext _dbContext = new AppDbContext();
            try
            {
                var getExistingClient = _dbContext.InvoiceClientData.FirstOrDefault(c => c.PatientId == id);
                if (getExistingClient != null)
                {
                    _dbContext.InvoiceClientData.Remove(getExistingClient);
                    _dbContext.SaveChanges();
                }
                else
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}