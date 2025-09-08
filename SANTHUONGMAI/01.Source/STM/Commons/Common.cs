using BSS;
using STM.Model;
using STM.Ultilities;
using STM.ViewModels;
using MoreLinq;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
public static class Common
{

    public static string ObjToT<T>(object obj, out T outputT)
    {
        outputT = default(T);

        try
        {
            // Chuyển đối tượng thành chuỗi JSON
            string msg = ObjToJson(obj, out string json);
            if (msg.Length > 0) return msg;

            // Deserialize JSON thành danh sách các phần tử kiểu T
            outputT = JsonConvert.DeserializeObject<T>(json);

            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }

    public static string ObjToListT<T>(object obj, out List<T> listT)
    {
        listT = new List<T>();

        try
        {
            // Chuyển đối tượng thành chuỗi JSON
            string msg = ObjToJson(obj, out string json);
            if (msg.Length > 0) return msg;

            // Deserialize JSON thành danh sách các phần tử kiểu T
            listT = JsonConvert.DeserializeObject<List<T>>(json);

            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }

    public static string ObjToJson(object obj, out string outputJson)
    {
        outputJson = "";
        try
        {
            if (obj == null)
            {
                return "ObjToJson obj is null";
            }

            outputJson = JsonConvert.SerializeObject(obj);
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }


    public static List<object> ObjectToList(this object obj)
    {
        List<object> list = new List<object>();

        // Lấy danh sách các thuộc tính của đối tượng
        PropertyInfo[] properties = obj.GetType().GetProperties();

        // Fill data vào list
        if (obj.GetType().GetProperties().Length <= 0 || obj is string)
        {
            list.Add(obj);

        }
        else
        {
            // Nếu có, thêm các thuộc tính vào danh sách
            foreach (PropertyInfo prop in properties)
            {
                var value = prop.GetValue(obj);
                list.Add(value);
            }
        }

        return list;
    }
    public static Dictionary<string, List<object>> ListToDictionary<T>(List<T> listData)
    {
        Dictionary<string, List<object>> datas = new Dictionary<string, List<object>>();

        // Kiểm tra xem danh sách có phần tử hay không
        if (listData.Count > 0)
        {
            // Lấy danh sách các thuộc tính của đối tượng đầu tiên trong listData
            var properties = typeof(T).GetProperties();

            // Tạo các cột dữ liệu trong từ điển datas
            foreach (var prop in properties)
            {
                datas[prop.Name] = new List<object>();
            }

            // Đổ dữ liệu cho từng cột
            foreach (var item in listData)
            {
                foreach (var prop in properties)
                {
                    // Kiểm tra nếu thuộc tính là kiểu DateTime
                    if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                    {
                        // Chuyển đổi giá trị DateTime thành chuỗi có định dạng mong muốn
                        datas[prop.Name].Add(prop.GetValue(item) != null ? ((DateTime)prop.GetValue(item)).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "");
                    }
                    else
                    {
                        // Thêm giá trị của thuộc tính vào danh sách
                        datas[prop.Name].Add(prop.GetValue(item));
                    }
                }
            }
        }

        return datas;
    }

    public static Dictionary<string, List<object>> ConvertDictionary(Dictionary<string, List<string>> stringDictionary)
    {
        Dictionary<string, List<object>> objectDictionary = stringDictionary
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Cast<object>().ToList()
            );

        return objectDictionary;
    }

    public static string GetPaymentTypeName(this int PaymentType)
    {
        return CacheSystemKey.GetDescriptionByParentKey("INVOICE_PAYMENT_TYPE", PaymentType);
    }

    public static string GetReceiptActionTypeName(this int ReceiptAction)
    {
        switch (ReceiptAction)
        {
            case 0: return "Tạo mới hóa đơn";
            case ReceiptModifyType.ThayThe: return "Thay thế hóa đơn";
            case ReceiptModifyType.Tang: return "Điều chỉnh tăng hóa đơn";
            case ReceiptModifyType.Giam: return "Điều chỉnh giảm hóa đơn";
            case ReceiptModifyType.DieuChinhThongTin: return "Sửa thông tin hóa đơn";
        }
        return "Action không hợp lệ";
    }
    public static List<T> SelectTypeExcept<T>(string fieldName, List<T> items)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        var result = new List<T>();

        foreach (var item in items)
        {
            var newItem = Activator.CreateInstance<T>();
            foreach (var property in properties)
            {
                if (property.Name != fieldName)
                {
                    property.SetValue(newItem, property.GetValue(item));
                }
            }
            result.Add(newItem);
        }
        return result;
    }
    public static string ConcatListObjectPropertyData<T1, T2>(List<T1> ListOriginal, List<T2> ListDestination, string exceptProperties = null) where T1 : class where T2 : class, new()
    {
        string result = "";

        ListDestination = ListDestination ?? new();
        if (ListOriginal == null) return result;
        foreach (var obj1 in ListOriginal)
        {
            // Tạo một đối tượng mới của T2
            T2 newObj2 = new T2();

            // Sử dụng hàm CopyObjectPropertyData để sao chép các thuộc tính từ obj1 sang newObj2
            string copyResult = BSS.Common.CopyObjectPropertyData(obj1, newObj2, exceptProperties);

            // Nếu có lỗi xảy ra trong quá trình sao chép, ghi lại kết quả
            if (!string.IsNullOrEmpty(copyResult))
            {
                result += copyResult + Environment.NewLine;
            }

            // Thêm newObj2 vào list2
            ListDestination.Add(newObj2);
        }

        return result;
    }
    public static string DeleteValueByObjectID(List<string> ListTable, string ObjectName, string ObjectID, out string StringConcat)
    {
        StringConcat = "";
        if (ListTable.Count == 0) return "";
        else
        {
            foreach (var table in ListTable)
            {
                StringConcat += $" DELETE FROM {table} WHERE {table}.{ObjectName} = '{ObjectID}';";
            }
        }
        return "";
    }
    public static int CheckTypeFile(this string fileName)
    {

        if (fileName.ToLower() == "pdf")
        {
            return 1;
        }
        else if (Constant.IMAGE_EXTENDS.Contains(fileName.ToLower()))
        {
            return 2;
        }

        return 3;
    }
    public static string ToString(this DateTime? date, string format = "dd/MM/yyyy")
    {
        if (date == null) return "";
        return (date ?? DateTime.Now).ToString(format);
    }
    public static async Task<byte[]> DownloadFileAsBytesAsync(string url)
    {
        using (HttpClient httpClient = new HttpClient())
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
    public static IEnumerable<Tuple<T1, T2>> CrossJoin<T1, T2>(this IEnumerable<T1> sequence1, IEnumerable<T2> sequence2)
    {
        return sequence1.SelectMany(t1 => sequence2.Select(t2 => Tuple.Create(t1, t2)));
    }
    public static string ConvertObjectJsonToXml(string jsonData, string xmlParent, out string result)
    {
        result = string.Empty;

        try
        {
            // Using Newtonsoft.Json to deserialize JSON
            dynamic jsonObject = JsonConvert.DeserializeObject(jsonData);

            // Creating an XmlDocument and adding root element
            XmlDocument xmlDocument = new XmlDocument();
            XmlElement rootNodeParent = xmlDocument.CreateElement($"{xmlParent}");
            xmlDocument.AppendChild(rootNodeParent);
            rootNodeParent.SetAttribute("xmlns", "http://tempuri.org/");
            // Adding elements and attributes from JSON data
            foreach (var property in jsonObject)
            {
                XmlElement node = xmlDocument.CreateElement(property.Name);
                node.InnerText = property.Value.ToString();
                rootNodeParent.AppendChild(node);
            }
            string xmlOutput = xmlDocument.OuterXml;
            result = $"<?xml version='1.0' encoding='utf-8'?><soap:Envelope xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns:soap='http://schemas.xmlsoap.org/soap/envelope/'><soap:Body>{xmlOutput}</soap:Body></soap:Envelope>";
            return string.Empty;
        }
        catch (Exception ex)
        {
            return $"{ex.Message}; StackTrace: {ex.StackTrace}";
        }
    }
    public static string ConvertObjectJsonToXml(string input, out string result)
    {
        result = $"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ipas='http://ipas.wipo.int/IpasServices'><soapenv:Header/><soapenv:Body>{input}</soap:Body></soap:Envelope>";
        return string.Empty;
    }
    public static string ConvertObjectJsonToXml(string jsonData, string Header, string Bottom, string xmlParent, out string result)
    {
        result = string.Empty;

        try
        {
            // Using Newtonsoft.Json to deserialize JSON
            dynamic jsonObject = JsonConvert.DeserializeObject(jsonData);

            // Creating an XmlDocument and adding root element
            XmlDocument xmlDocument = new XmlDocument();
            XmlElement rootNodeParent = xmlDocument.CreateElement($"{xmlParent}");
            xmlDocument.AppendChild(rootNodeParent);
            // Adding elements and attributes from JSON data
            foreach (var property in jsonObject)
            {
                XmlElement node = xmlDocument.CreateElement(property.Name);
                node.InnerText = property.Value.ToString();
                rootNodeParent.AppendChild(node);
            }
            string xmlOutput = xmlDocument.OuterXml;
            result = $"{Header}{xmlOutput}{Bottom}";
            return string.Empty;
        }
        catch (Exception ex)
        {
            return $"{ex.Message}; StackTrace: {ex.StackTrace}";
        }
    }

    //public static Result ToResultError<T, F>(this T obj, string message, F input, UserToken userToken)
    //{
    //    _Log.WriteActivity(message, "", userToken.UserID, userToken.IpAddress, "Request: " + JsonConvert.SerializeObject(input) + " .Response: " + JsonConvert.SerializeObject(obj), 2);
    //    L
    //    return new Result(1, obj, false);
    //}
    public static Result ToResultOk<T, F>(this T obj, string message, F input, UserToken userToken)
    {
        return new Result(0, obj, false);
    }
    //public class Result2 : Result
    //{
    //    public static Result GetResultOk<T>(T input, string message, UserToken userToken)
    //    {
    //        return GetResultOk();
    //    }
    //}
    public static string GettDataPrintf<S, T>(string Store, S search, out T result) where S : class where T : class
    {
        result = null;
        string msg = string.Empty;
        msg = DBM_RO.GetOne($"{Store}", search, out result);
        return "";
    }
    public static string GetText(this int? value)
    {
        return value is null ? "" : ((value ?? 0).ToString("N0") + " đ").Replace(",", ".");
    }
    public static string GetText(this int value, int Type = 0)
    {
        return (value.ToString("N0") + (Type == 0 ? " đ" : "")).Replace(",", ".");
    }
    public static string GetText(this long value, int Type = 0)
    {
        return (value.ToString("N0") + (Type == 0 ? " đ" : "")).Replace(",", ".");
    }
    public static string GetText(this long? value, int Type = 0)
    {
        return ((value ?? 0).ToString("N0") + (Type == 0 ? " đ" : "")).Replace(",", ".");
    }
    public static string GetDateInfo(this DateTime? date, string format = "dd/MM/yyyy")
    {
        if (date == null) return "";
        return date.Value.ToStringDDMMYYYY("");
    }
    public static string Paging<T, TL>(string storeName, T parameters, out int Total, out List<TL> lt) where T : class where TL : class
    {
        lt = null; Total = 0;
        string text = DBM_RO.GetList(storeName, parameters, new List<string> { "pTotal" }, out List<Object> ltTotal, out lt);
        if (text.Length > 0)
        {
            return text;
        }
        Total = ltTotal[0].ToNumber(0);
        return "";
    }
    public static long ToTicks(this DateTime? date)
    {
        return date is null ? 0 : new DateTimeOffset((date ?? DateTime.MinValue)).ToUnixTimeMilliseconds();
    }
    public static bool IsGuidEmpty(this Guid guid)
    {
        return guid == Guid.Empty;
    }
    public static bool IsEmpty(this string text)
    {
        return string.IsNullOrWhiteSpace(text);
    }
    public static bool IsEmpty<T>(this List<T> lt)
    {
        return lt == null || lt.Count == 0;
    }
    public static DateTime? RemoveTime(this DateTime? date)
    {
        var dateTemp = date ?? DateTime.MinValue;
        return dateTemp == DateTime.MinValue ? null : dateTemp.Date;
    }
    public static DateTime? AddDays(this DateTime? date, int day)
    {
        return date == null ? null : (date ?? DateTime.MinValue).AddDays(day);
    }
    // Lấy ra tất cả các fields không được đánh dấu [JsonIgnore]
    private static IEnumerable<PropertyInfo> GetPropertiesWithAttribute<TType, TAttribute>()
    {
        Func<PropertyInfo, bool> matching =
                property => !property.GetCustomAttributes(typeof(TAttribute), false)
                                    .Any();

        return typeof(TType).GetProperties().Where(matching);
    }
    /// <summary>
    /// Trả ra thông tin thay đổi của 1 Object (loại bỏ các trường được đánh dấu [JsonIgnore])
    /// </summary>
    /// <param name="OldObject"></param>
    /// <param name="NewObject"></param>
    /// <param name="text"></param>
    /// <returns></returns>
    public static string GetModificationInforOfData<T, TL>(T OldObject, TL NewObject, out string text)
    {
        string msg = "";
        text = "";
        var properties = GetPropertiesWithAttribute<T, System.Text.Json.Serialization.JsonIgnoreAttribute>();
        if (!properties.Any()) { return Log.ProcessError("Không tìm thấy field nào của đối tượng. " + OldObject.GetType().Name); }

        foreach (var f in properties)
        {

            var attributes = f.GetCustomAttributes(typeof(DescriptionAttribute), true);
            var description = "";

            if (attributes.Length > 0) { description = ((DescriptionAttribute)attributes[0]).Description; }
            else { description = f.Name; }

            msg = GetFieldValue(NewObject, f.Name, out object ValueNewObject);
            if (msg.Length > 0) { return msg; }
            msg = GetFieldValue(OldObject, f.Name, out object ValueOldObject);
            if (msg.Length > 0) { return msg; }

            string ValueNewObjectString = ValueNewObject.ObjToString();
            string ValueOldObjectString = ValueOldObject.ObjToString();

            if (!ValueNewObjectString.Equals(ValueOldObjectString))
            {
                text += $" {description}: '{ValueOldObjectString}' => '{ValueNewObjectString}'; ";
            }
        }

        return msg;
    }
    /// <summary>
    /// Lấy ra giá trị của 1 field trong object
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="propertyName"></param>
    /// <param name="result"></param>
    /// <returns></returns>
    public static string GetFieldValue(object obj, string propertyName, out object result)
    {
        result = null;
        try
        {
            result = obj.GetType().GetProperty(propertyName)?.GetValue(obj, null);
            return "";
        }
        catch (Exception ex) { return $"Không thể lấy giá trị của field. {ex.Message}"; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="items"></param>
    /// <returns></returns>
    public static DataTable IEnumerableToDataTable<T>(this List<T> items)
    {
        var tb = new DataTable(typeof(T).Name);

        PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            tb.Columns.Add(prop.Name, prop.PropertyType);
        }

        foreach (var item in items)
        {
            var values = new object[props.Length];
            for (var i = 0; i < props.Length; i++)
            {
                values[i] = props[i].GetValue(item, null);
            }

            tb.Rows.Add(values);
        }

        return tb;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static DataTable CreateDataTable(IEnumerable source)
    {
        var table = new DataTable();
        int index = 0;
        var properties = new List<PropertyInfo>();
        foreach (var obj in source)
        {
            if (index == 0)
            {
                foreach (var property in obj.GetType().GetProperties())
                {
                    if (Nullable.GetUnderlyingType(property.PropertyType) != null)
                    {
                        continue;
                    }
                    properties.Add(property);
                    table.Columns.Add(new DataColumn(property.Name, property.PropertyType));
                }
            }
            object[] values = new object[properties.Count];
            for (int i = 0; i < properties.Count; i++)
            {
                values[i] = properties[i].GetValue(obj);
            }
            table.Rows.Add(values);
            index++;
        }
        return table;
    }

    public static string DowLoadFileFromUrl(string url, out MemoryStream memoryStream)
    {
        memoryStream = null;
        try
        {
            using (var client = new WebClient())
            {
                var content = client.DownloadData(url);
                memoryStream = new MemoryStream(content);
            }
        }
        catch (Exception ex)
        {
            return ex.Message + ". Stacktrace: " + ex.StackTrace;
        }
        return "";
    }

    public static long? GetTick(DateTime? date)
    {
        return date == null ? null : new DateTimeOffset(date ?? DateTime.Now).ToUnixTimeMilliseconds();
    }
    public static string GetDefaultPassword(string input, DateTime date, out string defaultPassword)
    {
        int day = date.Day - 1;
        string pw = null;
        if (day <= 0) pw = "00";
        else if (day < 10) pw = $"0{day}";
        else pw = $"{day}";
        defaultPassword = $"Ab{pw}@{input}";
        return "";
    }

    //Dong bo wipo
    public static string GetDataTableFromExcelFile(Stream fileStream, out DataTable dt)
    {
        string text = "";
        dt = null;
        text = GetDataTableFromXlsx(fileStream, out dt);
        if (text.Length > 0)
        {
            return text;
        }

        return text;
    }

    public static string GetDataTableFromXlsx(Stream fileStream, out DataTable dt)
    {
        string result = "";
        dt = null;
        int i = 1;
        int j = 1;
        try
        {
            using ExcelPackage excelPackage = new ExcelPackage(fileStream);

            var a = excelPackage.Workbook?.Worksheets?.Count;
            ExcelWorksheet excelWorksheet = excelPackage.Workbook?.Worksheets?.First();
            int valueOrDefault = (excelWorksheet?.Dimension?.End?.Column).GetValueOrDefault();
            if (valueOrDefault < 1)
            {
                return "Sheet đầu tiên trống";
            }

            dt = new DataTable();
            for (j = 1; j <= valueOrDefault; j++)
            {
                dt.Columns.Add($"Column {j}");
            }

            for (; i <= excelWorksheet.Dimension.End.Row; i++)
            {
                ExcelRange excelRange = excelWorksheet.Cells[i, 1, i, excelWorksheet.Dimension.End.Column];
                DataRow dataRow = dt.Rows.Add();
                foreach (ExcelRangeBase item in excelRange)
                {
                    j = 1;
                    string format = item.Style.Numberformat.Format;
                    object value = item.Value;
                    if (format.Contains("yyyy") || format.Contains("yy"))
                    {
                        object value2 = item.Value;
                        DateTime dateTime = DateTime.MinValue;
                        if (value2 is double)
                        {
                            dateTime = DateTime.FromOADate((double)value2);
                        }
                        else if (value2 is DateTime)
                        {
                            dateTime = (DateTime)value2;
                        }
                        else if (value2 == null)
                        {
                            value = null;
                        }
                        else
                        {
                            try
                            {
                                dateTime = DateTime.ParseExact(value2.ToString()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            catch
                            {
                            }
                        }

                        if (dateTime != DateTime.MinValue)
                        {
                            value = dateTime.ToString("dd/MM/yyyy");
                        }
                    }

                    dataRow[item.Start.Column - 1] = value;
                }
            }
        }
        catch (Exception ex)
        {
            dt = null;
            result = ex.ToString() + " @Row-Col: #" + i + "-" + j;
        }

        return result;
    }
    public static string ObjToString(this object obj)
    {
        if (obj == null)
        {
            return "";
        }

        return obj.ToString();
    }
    public static string ToUnicodeString(this string str)
    {
        if (str.IsEmpty()) return "";
        // escape special charcter xml
        str = str.XmlEscape();
        str = Regex.Replace(str, @"[\p{L}-[a-zA-Z]]", m =>
                string.Join(string.Empty, m.Value.Select(c => string.Format("&#x{0:X};", Convert.ToInt32(c))).ToArray()));
        return str;
    }

    public static string XmlEscape(this string unescaped)
    {
        XmlDocument doc = new XmlDocument();
        XmlNode node = doc.CreateElement("root");
        node.InnerText = unescaped;
        return node.InnerXml;
    }

    public static string XmlUnescape(this string escaped)
    {
        XmlDocument doc = new XmlDocument();
        XmlNode node = doc.CreateElement("root");
        node.InnerXml = escaped;
        return node.InnerText;
    }

    public static T GetRandomByArray<T>(T[] listData)
    {
        Random random = new();
        return listData[random.Next(0, listData.Length)];
    }

    public static DateTime RandomDatetime()
    {
        DateTime start = new DateTime(1995, 1, 1);
        int range = (DateTime.Today - start).Days;
        return start.AddDays(new Random().Next(range));
    }

    /// <summary>
    /// Random số từ 1 đến n
    /// </summary>
    /// <param name="n"></param>
    /// <returns></returns>
    public static int RandomFrom1ToN(int n)
    {
        return new Random().Next(1, n + 1);
    }

    /// <summary>
    /// Random số từ 1 đến n
    /// </summary>
    /// <param name="n"></param>
    /// <returns></returns>
    public static int RandomNumberFromTo(int from, int to)
    {
        return new Random().Next(from, to + 1);
    }
    public static string ToRegionName(this object obj, string defaultvalue)
    {
        try
        {
            string msg = DBM.GetOne("usp_Region_GetName", new { RegionID = obj }, out string RegionName);
            if (msg.Length > 0) return string.Empty;
            return RegionName.ObjToString();
        }
        catch
        {
            return defaultvalue;
        }
    }
}
