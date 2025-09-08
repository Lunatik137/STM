using System;

namespace STM.ViewModels
{
    public class CronJobSyncSendMailVM
    {
        public string Subject { get;set;}
        public string Body { get;set;}
        public int CountError {get;set;}
        public int Status { get; set; } = 1;
        public DateTime LastUpdate {get;set;}
        public DateTime CreateDate {get;set;} = DateTime.Now;
        public string Message {get;set;}
        public string Email { get; set; }
        public int ID { get; set; }
        public string ReceiptFile { get; set; }
    }
    public class CronjobQrCode
    {
        public Guid DossierID { get; set; }
        public int CountError { get; set; }
        public int Status { get; set; }
        public DateTime LastUpdate { get; set; }
        public DateTime CreateDate { get; set; }
        public string Message { get; set; }
        public string OwnerName { get; set; }
        public string Represent { get; set; }
        public long TotalFee { get; set; }
        public string DonVi { get; set; }
        public string ProfileCode { get; set; }
    }

    //public class CronjobESign
    //{
    //    public long Id { get; set; }
    //    public string ObjectGuid { get; set; }
    //    public string UserId { get; set; }
    //    public string FilePathPublic { get; set; }
    //    public string FilePathPrivate { get; set; }
    //    public string transaction_id { get; set; }
    //    public string ca_name { get; set; }
    //    public string user_id { get; set; }
    //    public string serial_number { get; set; }
    //    public string doc_id { get; set; }
    //    public int Type { get; set; }
    //    public int Status { get; set; }
    //}
}
