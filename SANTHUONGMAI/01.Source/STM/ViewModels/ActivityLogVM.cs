using System;
using System.Collections.Generic;
using System.IO;

namespace STM.ViewModels
{
    public class ReadExcelVM
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string ID { get; set; }
        public string Email { get; set; }
    }
    public class ReadRarVM
    {
        public Stream file { get; set; }
        public string fileName { set; get; }
    }
    public class ActivityLogExprortPDFVM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string DepartmentName { get; set; }
        public List<ActivityLogVM> ListExprort { get; set; }
    }
    public class ActivityLogUserVM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
    public class ActivityLogInputVM
    {
        public string UserName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public Guid DepartmentID { get; set; }
    }
    public class ActivityLogVM
    {
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Content { get; set; }
        public string InOutput { get; set; }
        public string IP { get; set; }
        public DateTime CreateDate { get; set; }
        public int Status { get; set; }

        //public string TimeAgo
        //{
        //    get
        //    {
        //        var TimeSpanAgo = DateTime.Now - CreateDate;
        //        if ((int)TimeSpanAgo.TotalDays > 365) { return $"{(int)(TimeSpanAgo.TotalDays / 365)} năm trước"; }
        //        if ((int)TimeSpanAgo.TotalDays > 30) { return $"{(int)(TimeSpanAgo.TotalDays / 30)} tháng trước"; }
        //        if ((int)TimeSpanAgo.TotalDays > 7) { return $"{(int)(TimeSpanAgo.TotalDays / 7)} tuần trước"; }
        //        if ((int)TimeSpanAgo.TotalDays > 0) { return $"{(int)(TimeSpanAgo.TotalDays)} ngày trước"; }
        //        if ((int)TimeSpanAgo.TotalHours > 0) { return $"{(int)(TimeSpanAgo.TotalHours)} giờ trước"; }
        //        if ((int)TimeSpanAgo.TotalMinutes > 0) { return $"{(int)(TimeSpanAgo.TotalMinutes)} phút trước"; }
        //        if ((int)TimeSpanAgo.TotalSeconds > 0) { return $"{(int)(TimeSpanAgo.TotalSeconds)} giây trước"; }
        //        return $"Vừa xong";
        //    }
        //}
    }
    public class Activity
    {
        public string UserName { get; set; }
        public string LogContent { get; set; }
        public string Content { get; set; }
        public string InOutput { get; set; }
        public string PayCode { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
