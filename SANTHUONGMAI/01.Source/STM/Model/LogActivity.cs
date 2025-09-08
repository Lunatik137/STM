using System;


public class LogActivity
{
    //public long Id { get; set; }
    public DateTime CreateDate { get; set; } = DateTime.Now;
    public string LogContent { get; set; }
    public string IP { get; set; }
    public string UserID { get; set; }
    public string ObjectGuid { get; set; }
    public string InOutput { get; set; }
}

