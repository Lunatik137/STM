using System;

namespace STM.ViewModels
{
    public class PrintfVM
    {
        public string DossierCateCode { get; set; }
        public Guid DossierID { get; set; }
        public bool IsSyncWipo { get; set; } = false;
        public int Type { get; set; } = 1;
        public int convertType { get; set; } = 1;

    }
}
