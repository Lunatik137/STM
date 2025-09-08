using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace STM.ViewModels
{
    public class PositionUpdateVm
    {

        public Guid PositionID { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập tên Chức vụ")]
        [MaxLength(250, ErrorMessage = "Tên chức vụ lớn hơn 250 kí tự")]
        public string PositionName { get; set; }
        public int Level { get; set; }
        public string Note { get; set; }
        [Range(1, 2, ErrorMessage = "Vui lòng chọn loại Chức danh/Chức vụ")]
        public int Type { get; set; }
    }
    public class PositionInsertVm
    {
        [JsonIgnore]
        public Guid PositionID { get; set; }

        [Required(ErrorMessage = "Bạn chưa nhập tên Chức vụ")]
        [MaxLength(250, ErrorMessage = "Tên chức vụ lớn hơn 250 kí tự")]
        public string PositionName { get; set; }
        public int Level { get; set; }
        public string Note { get; set; }
        [Range(1, 2, ErrorMessage = "Vui lòng chọn loại Chức danh/Chức vụ")]
        public int Type { get; set; }
    }
}
