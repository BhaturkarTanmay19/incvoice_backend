using Invoice_Application.Model;
using Invoice_Application.Models;
namespace Invoice_Application.AllInvoiceDBO
{
    public class AllInvoiceDBOClass
    {
        public InvoicePlayLoadModel GetInvoiceClientByID(string InvoiceID)
        {
            using (AppDbContext dbContext = new AppDbContext())
            {
                try
                {
                    var item = dbContext.CreatedInvoiceTables
                        .FirstOrDefault(i => i.InvoiceNumber.ToString() == InvoiceID);
                    var Clientservices = dbContext.ClientServices
                        .Where(s => s.MastInvoiceId == item.InvoiceId)
                        .ToList();
                    List<MedicalService> servicesList = new List<MedicalService>(); 
                    List<MedicalServicesModel> servicesModelList = new List<MedicalServicesModel>();
                    foreach (var service in Clientservices)
                    {
                        //var serviceModel = new MedicalServicesModel
                        //{
                        //    serviceId = service.ServiceId.ToString(),
                        //    serviceCode = service.ServiceCode,
                        //    serviceName = service.ServiceName,
                        //    description = service.Description,
                        //    sessionDate = service.SessionDate,
                        //    duration = service.Duration,
                        //    quantity = service.Quantity,
                        //    unitPrice = service.UnitPrice,
                        //    totalAmount = service.TotalAmount
                        //};
                        //servicesList.Add(serviceModel);
                        var Medicalservice= dbContext.MedicalServices
                            .FirstOrDefault(ms => ms.Id == service.ServiceId);
                        if(Medicalservice != null)
                        {
                            servicesList.Add(Medicalservice);
                        }
                        MedicalServicesModel servicesModel = new MedicalServicesModel
                        {
                            serviceId = Medicalservice.ServiceId,
                            serviceCode = Medicalservice.ServiceCode,
                            serviceName = Medicalservice.ServiceName,
                            description = Medicalservice.Description,
                            sessionDate = Medicalservice.ServiceDate ?? DateTime.Now,
                            duration = Convert.ToInt32(service.ServiceDuration),
                            quantity = Convert.ToInt32(service.ServiceQuantity),
                            unitPrice = Medicalservice.UnitPrice ?? 0,
                            totalAmount = (Medicalservice.UnitPrice ?? 0) * Convert.ToInt32(service.ServiceQuantity)
                        };
                        servicesModelList.Add(servicesModel);

                    }
                    if (item != null)
                    {
                        var invoice = new InvoicePlayLoadModel
                        {
                            InvoiceNumber = item.InvoiceNumber,
                            InvoiceDate = item.InvoiceDate,
                            DueDate = item.DueDate,
                            PatientId = item.PatientId.ToString(),
                            Services = servicesModelList,
                            ServiceSubTotal = item.ServiceSubTotal,
                            ServiceTax = item.ServiceTax,
                            ServiceDiscount = item.ServiceDiscount,
                            ServiceTotal = item.ServiceTotal
                        };
                        return invoice;
                    }
                    return null;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
    }
}
