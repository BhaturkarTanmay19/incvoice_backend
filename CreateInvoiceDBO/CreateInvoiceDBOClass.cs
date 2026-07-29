using Invoice_Application.Model;
using Invoice_Application.Models;
using Microsoft.IdentityModel.Logging;
using System.Security.Claims;

namespace Invoice_Application.CreateInvoiceDBO
{
    public class CreateInvoiceDBOClass
    {
        public List<MedicalServicesModel> getMedicalServiceList()
        {
            List<MedicalServicesModel> medicalServiceList = new List<MedicalServicesModel>(); 
            AppDbContext dbContext = new AppDbContext();
            var DBmedicalServiceList = dbContext.MedicalServices.ToList();
            if(DBmedicalServiceList == null || DBmedicalServiceList.Count == 0)
            {
                return null;
            }
            foreach (var item in DBmedicalServiceList)
            {
                MedicalServicesModel newMedicalService = new MedicalServicesModel();
                newMedicalService.serviceId = item.ServiceId;
                newMedicalService.serviceCode = item.ServiceCode;
                newMedicalService.serviceName = item.ServiceName;
                newMedicalService.description = item.Description ?? "";
                newMedicalService.unitPrice = (int)item.UnitPrice;
                medicalServiceList.Add(newMedicalService);
            }
            return medicalServiceList;
        }

        public bool GenerateInvoiceDBO(InvoicePlayLoadModel invoiceModel)
        {
            using (AppDbContext dbContext = new AppDbContext())
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    var existingClientData = dbContext.InvoiceClientData
                        .FirstOrDefault(c => c.PatientId == invoiceModel.PatientId);

                    if (existingClientData == null)
                        return false;

                    CreatedInvoiceTable newInvoice = new CreatedInvoiceTable
                    {
                        InvoiceNumber = invoiceModel.InvoiceNumber,
                        InvoiceDate = invoiceModel.InvoiceDate,
                        DueDate = invoiceModel.DueDate,
                        PatientId = existingClientData.ClientId,
                        ServiceSubTotal = invoiceModel.ServiceSubTotal,
                        ServiceTax = invoiceModel.ServiceTax,
                        ServiceDiscount = invoiceModel.ServiceDiscount,
                        ServiceTotal = invoiceModel.ServiceTotal
                    };

                    dbContext.CreatedInvoiceTables.Add(newInvoice);
                    dbContext.SaveChanges(); // Needed to generate Invoice ID

                    foreach (var item in invoiceModel.Services)
                    {
                        var existingMedicalService = dbContext.MedicalServices
                            .FirstOrDefault(s => s.ServiceId == item.serviceId);

                        if (existingMedicalService == null)
                            throw new Exception("Medical Service not found");

                        ClientService newService = new ClientService
                        {
                            ServiceId = existingMedicalService.Id,
                            ServiceQuantity = item.quantity,
                            ServiceDate = item.sessionDate,
                            ServiceDuration = item.duration,
                            MastInvoiceId = newInvoice.InvoiceId   // FK
                        };

                        dbContext.ClientServices.Add(newService);
                    }

                    dbContext.SaveChanges();
                    transaction.Commit();

                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public List<InvoiceClientModel> GetInvoiceClients(int UserId)
        {
            List<InvoiceClientModel> list = new List<InvoiceClientModel>(); 
            try
            {
                AppDbContext _dbContext = new AppDbContext();
                
                var exstingCreatedInvioce = _dbContext.CreatedInvoiceTables.Where(x=>x.Userid == UserId).ToList();
                foreach(var item in exstingCreatedInvioce)
                {
                    var ClientName = _dbContext.InvoiceClientData
                                    .Where(x => x.ClientId == item.PatientId)
                                    .Select(x => x.PatientName)
                                    .FirstOrDefault();
                    InvoiceClientModel model = new InvoiceClientModel();
                    model.Id = item.InvoiceNumber;
                    model.Client = ClientName;
                    model.Date = item.InvoiceDate.ToString();
                    model.Amount = item.ServiceTotal.ToString();
                    model.Status = "Pending";
                    list.Add(model);
                }
                return list;
            }
            catch (Exception)
            {
                return null;

            }
        }

    }
}
