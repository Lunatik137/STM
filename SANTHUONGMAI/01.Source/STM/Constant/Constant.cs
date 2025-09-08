using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

public class Constant
{
    public static readonly IList<string> FILE_EXTENDS = new List<string> { "png", "jpg", "jpeg", "svg", "pdf", "docx", "xlsx", "doc", "xls", "zip", "rar", "webp" }.AsReadOnly();
    public static readonly IList<string> VIDEO_EXTENDS = new List<string> { "mp4", "avi", "mov" }.AsReadOnly();
    public static readonly IList<string> IMAGE_EXTENDS = new List<string> { "png", "jpg", "jpeg", "svg", "webp" }.AsReadOnly();
    public static readonly IList<string> DOCUMENT_EXTENDS = new List<string> { "pdf", "docx", "xlsx", "doc", "xls" }.AsReadOnly();
    public static readonly IList<string> COMPRESSION_EXTENDS = new List<string> { "zip", "rar" }.AsReadOnly();

    public static readonly string SEAWEED_SEVER = BSS.Common.GetSettingWithDefault("SEAWEED_SEVER", "103.163.215.105:9333") + "/dir/assign";
    public const int EXPIRE_TIME_5M = 5;
    public const string DEFAULT_PASSWORD_ENCODED = "DEFAULT_PASSWORD_ENCODED";
    public const string DEFAULT_PASSWORD = "User@123456";
    public const string TEMPLATE_FILE_EXPORT_ACTIVITY_LOG = "TEMPLATE_FILE_EXPORT_ACTIVITY_LOG";
    public const string COLLECTION = "CSHTT";
    public const string TOKEN_PAYMENT = "LKS8EsUdZgqMvzul_VNCERT";
    public const string USERNAME_DEFAULT_CA_NHAN = "CN_";
    public const string USERNAME_DEFAULT_TP_CHUC_DOANH_NGHIEP = "DN_";
    public const long MaxFileSize = 1L * 1024L * 1024L * 1024L; //1GB, adjust to your n
   
    // Esign Constant
    public static string ESIGN_URL = BSS.Common.GetSettingWithDefault("ESIGN_URL", "");
    public static string SP_ID = BSS.Common.GetSettingWithDefault("SP_ID", "");
    public static string SP_PASSWORD = BSS.Common.GetSettingWithDefault("SP_PASSWORD", "");
}

public class LogoSendMail
{
    public const string LOGO_CSHTT = "LOGO_CSHTT";
    public const string LOGO_MAIL = "LOGO_MAIL";
    public const string LOGO_MAIL_REJECT = "LOGO_MAIL_REJECT";
    public const string LOGO_CSHTT_2 = "LOGO_CSHTT_2";
}

public class NotifyType
{
    public const int DuyetDangKy = 1;
    public const int HoSo = 2;
    public const int XemDanhSachNhanVienKham = 3;
    public const int XemDanhSachKham = 4;
    public const int XemKetQuaKham = 5;
    public const int XemTraoDoiPhieu = 6;
    public const int XemDanhGiaDN = 7;
    public const int XemDanhGiaTCTD = 8;
    public const int XemTraoDoi = 9;
    public const int XemFileDinhKem = 10;
    public const int DangKyTaiKhoan = 11;
    public const int YeuCauHoTro = 12;
    public const int BaiViet = 13;
    public const int ThanhToan = 14;
    public const int XemDanhSachDuyetDangKy = 15;
    public const int XemDanhBaNguoiDaiDien = 16;

}
public class ContactStatus
{
    public const int ChuaHoTro = 1;
    public const int DaHoTro = 2;
    public const int TuChoi = 3;
    public const int ThuHoi = 4;
}
public class AccountType
{
    public const int KHCaNhan = 2;
    public const int KHToChuc = 3;
    public const int ToChucDaiDien = 1;
    public const int NguoiDaiDien = 4;
    public const int CanBoCuc = 5;
    public const int ChuyenVien = 6;
    public const int Admin = 9;
}


public class ExportType
{
    public const int Excel = 1;
    public const int Word = 2;
    public const int PDF = 3;
}
public class RoleType
{
    public const int PhongChucNang = 2;
    public const int KhachHang = 1;
}
public class CheckThemImport
{
    public const string Co = "Có thể thêm";
    public const string Khong = "Không thể thêm";
}
public class TabMenu
{
    public const int Dashbroad = 1;
    public const int MyDossierWaitingProcessing = 2;
    public const int MyDossierProcessing = 3;
    public const int ContactUser = 4;
    public const int Activity = 5;
    public const int UserRepresent = 6;
    public const int UserInfor = 7;
    public const int ConfigSign = 8;
    public const int DossierOnl = 9;
    public const int DossierOff = 10;
    public const int SingedResult = 11;
    public const int CollectFeesOnline = 12;
    public const int CollectFeesDirectly = 13;
    public const int ContactAdmin = 14;
    public const int CheckRegister = 15;
    public const int UserGuest = 16;
    public const int User = 17;
    public const int Position = 18;
    public const int AttachedDocuments = 19;
    public const int FeesAndCharges = 20;
    public const int LanguageCategory = 21;
    public const int AttachmentFileType = 22;
    public const int CategorySinglePerson = 23;
    public const int CountryDirectory = 24;
    public const int ConfigureQRpayment = 25;
    public const int ImageSize = 26;
    public const int DossierCate = 27;
    public const int Role = 28;
    public const int SystemLog = 29;
    public const int Reports = 30;
    public const int NumberConfiguration = 31;
    public const int Deposit = 35;
    public const int RequestChangeAccountInformation = 32;
    public const int Unpayed = 33;
    public const int Unsigned = 34;
    public const int Unit = 36;
    public const int Receipt = 37;
    public const int FeeAddOther = 38;
}
public class ButtonShow
{
    public static readonly string IsVisitTab = "IsVisitTab";                    // Check điều kiện hiển thị tab
    public static readonly string IsInsert = "IsInsert";                        // Thêm mới
    public static readonly string IsUpdate = "IsUpdate";                        // Chỉnh sửa
    public static readonly string IsDelete = "IsDelete";                        // Xóa
    public static readonly string IsPDF = "IsPDF";                              // Xem file PDF
    public static readonly string IsWord = "IsWord";                              // Xem file PDF
    public static readonly string IsExcel = "IsExcel";                              // Xem file PDF
    public static readonly string IsDetail = "IsDetail";                        // Xem chi tiết
    public static readonly string IsInsertItem = "IsInsertItem";                // Thêm mới mục 
    public static readonly string IsUpdateItem = "IsUpdateItem";                // Chỉnh sửa mục 
    public static readonly string IsDeleteItem = "IsDeleteItem";                // Xóa mục
    public static readonly string IsDetailItem = "IsDetailItem";                // Xem chi tiết mục
    public static readonly string IsImport = "IsImport";                        // Nhập dữ liệu
    public static readonly string IsExport = "IsExport";                        // Xuất dữ liệu
    public static readonly string IsResetPass = "IsResetPass";                  // Khôi phục mật khẩu
    public static readonly string IsView = "IsView";                            // Xem thông tin màn
    public static readonly string IsUpdateStatus = "IsUpdateStatus";            // Chỉnh sửa trang thái
    public static readonly string IsUpdateSort = "IsUpdateSort";                // Chỉnh sửa vị trí
    public static readonly string IsHistory = "IsHistory";                      // Xem lịch sử
    public static readonly string IsDetailHistory = "IsDetailHistory";          // Xem chi tiết lịch sử
    public static readonly string IsRestore = "IsRestore";                      // Khổi phục
    public static readonly string IsRefuse = "IsRefuse";                        //  
    public static readonly string IsInsertUpdateDept = "IsInsertUpdateDept";    //
    public static readonly string IsInsertUpdateMem = "IsInsertUpdateMem";      //
    public static readonly string IsDeleteDept = "IsDeleteDept";                //
    public static readonly string IsDeleteMem = "IsDeleteMem";                  //
    public static readonly string IsUpdateRoyalties = "IsUpdateRoyalties";      //  
    public static readonly string IsExportDetail = "IsExportDetail";            // Xuất chi tiết dữ liệu
    public static readonly string IsUpdateConfig = "IsUpdateConfig";            // Chỉnh sủa cấu hình
    public static readonly string IsReceive = "IsReceive";                      // Tiếp nhận
    public static readonly string IsPayment = "IsPayment";                      // Chứng từ thanh toán
    public static readonly string IsUpdateProfileCode = "IsUpdateProfileCode";  // Chỉnh sửa số đơn
    public static readonly string IsReason = "IsReason";                        // Lí do từ chối
    public static readonly string IsDestroyRecords = "IsDestroyRecords";        // Hủy số đơn
    public static readonly string IsLock = "IsLock";                            // Khóa
    public static readonly string IsBrowser = "IsBrowser";                      //
    public static readonly string IsConfirm = "IsConfirm";                      //
    public static readonly string Refuse = "IsConfirm";                         //
    public static readonly string IsRecall = "IsRecall";                        //
    public static readonly string IsPaymentConfirmation = "IsPaymentConfirmation";
    public static readonly string IsPaymentError = "IsPaymentError";
    public static readonly string IsUploadReceipt = "IsUploadReceipt";
    public static readonly string IsReceipt = "IsReceipt";
    public static readonly string IsViewRefundSlip = "IsViewRefundSlip";
    public static readonly string IsViewReceipt = "IsViewReceipt";
    public static readonly string IsRefunds = "IsRefunds";
    public static readonly string IsPaymentVouchers = "IsPaymentVouchers";             // Chứng từ thanh toán       
    public static readonly string IsSignature = "IsSignature";                         // Kí số                   
    public static readonly string IsRequest = "IsRequest";
    public static readonly string IsInsertKL = "IsInsertKL";
    public static readonly string IsInsertDD = "IsInsertDD";
    public static readonly string IsViewTranc = "IsViewTranc";
    public static readonly string IsInsertTranc = "IsInsertTranc";
    public static readonly string IsUpdateTranc = "IsUpdateTranc";
    public static readonly string IsDeleteTranc = "IsDeleteTranc";
    public static readonly string IsUpdatePaymentVouchers = "IsUpdatePaymentVouchers";
    public static readonly string IsUpdateReceipt = "IsUpdateReceipt";
    public static readonly string IsExportBLDT = "IsExportBLDT";
    public static readonly string IsExportPBT = "IsExportPBT";
    public static readonly string IsPrintBarcode = "IsPrintBarcode";
    public static readonly string IsReturn = "IsReturn";
    public static readonly string IsWipoSync = "IsWipoSync";
    // ...
    public static readonly string Unlock = "Unlock";
    public static readonly string CancelReturn = "CancelReturn";
    public static readonly string CancelDossier = "CancelDossier";
    public static readonly string SyncWipo = "SyncWipo";
}
public class SystemCate
{
    public const string DANH_MUC_TAI_LIEU_DINH_KEM = "TAI_LIEU";
    public const string DANH_MUC_PHI_LE_PHI = "PHI";
    public const string DANH_MUC_NGON_NGU = "NGON_NGU";
    public const string DANH_MUC_LOAI_FILE_DINH_KEM = "FILE_DINH_KEM";
    public const string DANH_MUC_KIEU_NGUOI_NOP_DON = "LOAI_NGUOI_NOP_DON";
    public const string DANH_MUC_QUOC_GIA = "QUOC_GIA";
    public const string CAU_HINH_QR_THANH_TOAN = "CAU_HINH_QR_THANH_TOAN";
    public const string KICH_THUOC_HINH_ANH = "KICH_THUOC_HINH_ANH";
    public const string CAU_HINH_KI_SO = "CAU_HINH_KI_SO";
    public const string CH_MA_DON_VI = "CH_MA_DON_VI";
    public const string CH_BIEN_LAI = "CH_BIEN_LAI";
    public const string PHI_BS_KHAC = "PHI_BS_KHAC";
}
//public class PostStatus
//{
//    public const int Nhap = 1;
//    public const int BienTap = 2;
//    public const int TrinhBay = 3;
//    public const int SoatLoi = 4;
//    public const int XuatBan = 5;
//}

public static class TypeLink
{
    public const int IMAGE_LINK = 1;
    public const int VIDEO_LINK = 2;
    public const int DOCUMENT_LINK = 3;
    public const int COMPRESSION_LINK = 4;
}

public static class ExpiredTime
{
    public const int ExpiredTimeCode = 120; // thời gian hết hạn của code 
}

public class PositionType
{
    public const int ChucDanh = 1;
    public const int ChucVu = 2;
}

public class CommonStatus
{
    public const int DangHoatDong = 1;
    public const int KhongHoatDong = 2;
}

public class DossierStatus
{
    public const int ChuaGui = 1;
    public const int ChoDuyet = 2;
    public const int DangThamDinh = 3;
    public const int ChoBoSung = 4;
    public const int DuyetThuHoi = 5;
    public const int KyDuyetThuHoi = 6;
    public const int BanHanhThuHoi = 7;
    public const int DaBanHanh = 8;
    public const int TuChoi = 9;
    public const int Nhap = 10;
    public const int DangXuLy = 11;
    public const int ChoTiepNhan = 12;
    public const int DaHuy = 13;
}


public class DossierSign
{
    public const int ChoKy = 1;
    public const int DaKy = 2;
}

public class DocumentTypeFile
{
    public const int GCN = 1;
    public const int SPDV = 2;
    public const int Khac = 3;
    public const int GCNBanKhaiTenDinhDanh = 4;
    public const int GCNThuHoi = 5;
    public const int GCNTenDinhDanh = 6;
    public const int GCNThayDoiThongTin = 7;
}
public class StringObject
{
    public StringObject(string data)
    {
        Data = data;
    }
    public StringObject()
    {
    }

    public string Data { get; set; }
}
public class ID
{
    public ID(Guid guidID)
    {
        GuidID = guidID;
    }
    public ID()
    {
    }

    public Guid GuidID { get; set; }
}

public class DeleteBykey
{
    public string TableName { get; set; }
    public string ObjectName { get; set; }
    public Guid ObjectID { get; set; }
}

public class BienLai
{
    // Chuyển sang lấy trong DB
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string BaseUrl = "https://cshttadmindemo.vnpt-invoice.com.vn";
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string Account = "cshttadmin";
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string ACpass = "Ab@12345678~";
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string username = "cshttrservices";
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string password = "123456aA@";
    // Lấy trong system cate
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string pattern = "01BLP0-001";
    //[JsonIgnore]
    //[Newtonsoft.Json.JsonIgnore]
    //public const string serial = "AB-23E";
    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public const string maDonVi = "000.00.19.G06";
    //public const string BaseUrl = "https://ubndquanbadinhadmindemo.vnpt-invoice.com.vn";
    //public const string Account = "ubndquanbadinhadmin";
    //public const string ACpass = "Einv@oi@vn#pt20";
    //public const string username = "ubndquanbadinhadminservice";
    //public const string password = "Einv@oi@vn#pt20";
    //public const string pattern = "01BLP0-001";
    //public const string serial = "BD-21E";
    //public const string maDonVi = "000.00.19.G06";
}

public class ReceiptModifyType
{
    public const int TaoMoi = 0;
    public const int ThayThe = 1;
    public const int Tang = 2;
    public const int Giam = 3;
    public const int DieuChinhThongTin = 4;
    public const int Huy = 5;
}

public class MultiThreadDatataBase
{
    public const string BulkCopy = "BulkCopy";
    public const string BulkMerge = "BulkMerge";
    public const string BulkDelete = "BulkDelete";
    public const string BulkCopyDynamic = "BulkCopyDynamic";
    public const string BulkMergeDynamic = "BulkMergeDynamic";
}

//1: Chưa xử lý, 2: Đang xử lý, 3: Đã xử lý, 4: Xử lý lỗi
public class QueueStatus
{
    public const int ChuaXyLy = 1;
    public const int DangXuLy = 2;
    public const int DaXuLy = 3;
    public const int XuLyLoi = 4;
}

