namespace Invoice_Application.Model
{
    public class InvoicePlayLoadModel
    {
        public string InvoiceNumber { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }

        public string PatientId { get; set; }
        public  List<MedicalServicesModel> Services { get; set; }

        //public int? ServiceQuantity { get; set; }

        //public DateTime? ServiceDate { get; set; }

        //public int? ServiceDuration { get; set; }
        //public List<ClientServicesModel> ClientServices { get; set; }

        public decimal? ServiceSubTotal { get; set; }
        public decimal? ServiceTax { get; set; }
        public decimal? ServiceDiscount { get; set; }
        public decimal? ServiceTotal { get; set; }
    }
}
