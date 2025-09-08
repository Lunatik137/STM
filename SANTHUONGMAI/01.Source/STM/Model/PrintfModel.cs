using System;
using System.Collections.Generic;

namespace STM.Model
{
    public class BanKhaiTenDinhDanh
    {
        public string Title { get; set; }
        public string DecreeNo { get; set; }
        public string Brandname { get; set; }
        public List<string> ltBrandname { get; set; }
        public string FormUse { get; set; }
        public string PurposeUse { get; set; }
        public string ProductAttached { get; set; }
        public string Fields { get; set; }

        public string RegisterName { get; set; }
        public string RegisterIdentify { get; set; }
        public string RegisterPhone { get; set; }
        public string RegisterEmail { get; set; }
        public string RegisterFax { get; set; }
        public string RegisterAddress { get; set; }
        public string ManagerName { get; set; }
        public string ManagerIdentify { get; set; }
        public string ManagerPhone { get; set; }
        public string ManagerEmail { get; set; }
        public string ManagerFax { get; set; }
        public string ManagerAddress { get; set; }
        public string ManagerGender { get; set; }
        public DateTime? ManagerBirthDay { get; set; }
        public string ManagerPosition { get; set; }
        public string RepresentativeName { get; set; }
        public string RepresentativeIdentify { get; set; }
        public string RepresentativePhone { get; set; }
        public string RepresentativeEmail { get; set; }
        public string RepresentativeFax { get; set; }
        public string RepresentativeAddress { get; set; }
        public string RepresentativeGender { get; set; }
        public DateTime? RepresentativeBirthDay { get; set; }
        public string RepresentativePosition { get; set; }
        public string PlaceSign { get; set; }

        public List<NhaMang> ListNhaMang { get; set; }
        public List<string> ListField { get; set; } = new List<string>();
        public List<AttachmentPrintf> ListAttachments { get; set; }
    }
    public class AttachmentPrintf
    {
        public string Name { get; set; }
        public string TypeName { get; set; }
        public int Type { get; set; }
        public string Url { get; set; }
    }
    public class NhaMang
    {
        public string Name { get; set; }
        public bool IsUse { get; set; }
    }
}
