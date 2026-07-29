using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.Diagnostics.Contracts;

namespace Invoice_Application.Model
{
    public class MedicalServicesModel
    {
        public string serviceId { get; set; }
        public string serviceCode { get; set; }      // Medical procedure code
        public string serviceName { get; set; }      // e.g., "Physiotherapy Session", "Consultation"
        public string description { get; set; }
        public DateTime sessionDate { get; set; }
        public int duration { get; set; }            // in minutes
        public int quantity { get; set; }            // number of sessions
        public decimal unitPrice { get; set; }       // price per session
        public decimal totalAmount { get; set; }
    }
}
