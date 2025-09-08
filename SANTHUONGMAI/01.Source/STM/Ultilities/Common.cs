using BSS;
using STM.Model;
using STM.Services;
using STM.Ultilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using MimeDetective;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using tusdotnet.Interfaces;
using tusdotnet.Models;
using tusdotnet.Models.Configuration;
using tusdotnet.Stores;
using System.Threading;
using STM.ViewModels;
using Elastic.Clients.Elasticsearch.MachineLearning;

public static class Ultils
{
    public static DateTime Jan1st1970 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    public static string StoreDisk = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Resources", "UploadPDF");
    public static ContentInspector Inspector = new ContentInspectorBuilder()
    {
        Definitions = MimeDetective.Definitions.Default.All()
    }.Build();
    public static long ConvertTimeToTick1970(this DateTime time)
    {
        return (long)(time.ToUniversalTime() - Jan1st1970).TotalSeconds;
    }
    public static long ConvertTimeToTick1970(this DateTime? time)
    {
        if (time == null) return 0;
        else return (long)(time.Value.ToUniversalTime() - Jan1st1970).TotalSeconds;
    }
    public static DateTime ChangeTickToDateTime1970(this long time)
    {
        return new DateTime(1970, 01, 01).AddSeconds(time).ToLocalTime().Date;
    }

    public static string GetDossierCateIdByPrefix(string Prefix, out string DossierCateId)
    {
        DossierCateId = "";
        if (string.IsNullOrEmpty(Prefix)) return "Prefix is null. Can't get dossiercate".ToMessageForUser();
        string msg = DBM_RO.GetOne("usp_DossierCate_GetIdByPrefix", new { Prefix }, out DossierCateId);
        if (msg.Length > 0) return msg;
        return "";
    }

    public static string GetPrefixByDossierCateID(string DossierCateID, out string Prefix)
    {
        Prefix = "";
        if (string.IsNullOrEmpty(DossierCateID)) return "DossierCateID đầu vào bị null".ToMessageForUser();
        string msg = DBM_RO.GetOne("usp_Prefix_GetByDossierCateID", new { DossierCateID }, out object Prefix1);
        if (msg.Length > 0) return msg;
        Prefix = Prefix1.ToString();
        return msg;
    }

    public static DateTime StartDay(this DateTime value)
    {
        return value.Date.AddSeconds(-1);
    }
    public static DateTime EndDay(this DateTime value)
    {
        return value.Date.AddDays(1);
    }
    public static string ToObject<T>(this JObject data, string key, out T t)
    {
        t = default(T);
        try
        {
            if (data == null || string.IsNullOrWhiteSpace(key)) return "key is null or empty @JObjectToOject";
            if (data[key] == null) return string.Format("data[key] is null (key: {0})", key);

            t = data[key].ToObject<T>();
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
    public static string ToString(this JObject data, string key, out string str)
    {
        str = "";
        try
        {
            if (string.IsNullOrWhiteSpace(key)) return "key is null or empty @JObjectToString";
            if (data[key] == null) return string.Format("data[key] is null (key: {0})", key);

            str = data[key].ToString();
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
    public static string ToNumber(this JObject data, string key, out int number)
    {
        number = 0;
        try
        {
            string msg = data.ToString(key, out string str);
            if (msg.Length > 0) return msg;

            number = int.Parse(str);
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
    public static string ToGuid(this JObject data, string key, out Guid guid)
    {
        guid = Guid.Empty;
        try
        {
            string msg = data.ToString(key, out string str);
            if (msg.Length > 0) return msg;

            guid = Guid.Parse(str);
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
    public static string ToDateTime(this JObject data, string key, out DateTime date)
    {
        date = DateTime.Now;
        try
        {
            string msg = data.ToString(key, out string str);
            if (msg.Length > 0) return msg;

            date = DateTime.Parse(str);
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
    public static string ToBool(this JObject data, string key, out bool b)
    {
        b = true;
        try
        {
            string msg = data.ToString(key, out string str);
            if (msg.Length > 0) return msg;

            b = bool.Parse(str);
            return "";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }
    public static bool IsValidDateTime(string value)
    {
        DateTime dateTime;
        if (DateTime.TryParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out dateTime))
        {
            return true;
        }
        return false;
    }
    public static void AddRange<T>(this ConcurrentBag<T> @this, IEnumerable<T> toAdd)
    {
        foreach (var element in toAdd)
        {
            @this.Add(element);
        }
    }
    public static void Remove<T>(this ConcurrentBag<T> bag, T item)
    {
        while (bag.Count > 0)
        {
            bag.TryTake(out T result);

            if (result != null && Equals(result, item))
            {
                break;
            }

            bag.Add(result);
        }
    }

    public static ContentResult GetCacheResponse(object cacheResponse)
    {
        var jsonSerializerSettings = new JsonSerializerSettings();
        var contentResult = new ContentResult
        {
            Content = JsonConvert.SerializeObject(cacheResponse, jsonSerializerSettings),
            ContentType = "application/json",
            StatusCode = 200
        };
        return contentResult;
    }

    public static DateTime? ToDateTime(this string s, string format)
    {
        try
        {
            var r = DateTime.ParseExact(s: s, format: format, provider: CultureInfo.CurrentCulture);
            return r;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    public static string GetClientIpAddress(HttpContext _httpContext)
    {
        string result = _httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault() ?? "";
        if (string.IsNullOrEmpty(result)) result = _httpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
        return result;
    }

    public static string GetListPaging<T>(dynamic searchInput, string storeName, string paggingID, out List<T> lt, out int total) where T : class
    {
        lt = null; total = 0;
        string msg = Paging.ExecByStoreMySQL(storeName, paggingID, searchInput, out lt, out total);
        return msg;
    }
    public static bool IsValid(this object obj, out List<ValidationResult> results)
    {
        results = new List<ValidationResult>();
        if (obj == null) return false;
        return Validator.TryValidateObject(obj, new ValidationContext(obj), results, true);
    }
    public static bool IsValid(this object obj, out string results)
    {
        results = "";
        if (obj == null) { results = "Dữ liệu đầu vào bị rỗng"; return false; }
        var listErr = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(obj, new ValidationContext(obj), listErr, true);
        if (!isValid) results = listErr.First().ErrorMessage;
        return isValid;
    }

    public static void AddActivityLog(string LogContent, string Ip = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        if (LogContent.Length > 10000) LogContent = LogContent.Substring(0, 9000);
        LogActivity log = new LogActivity()
        {
            CreateDate = DateTime.Now,
            IP = Ip,
            LogContent = MySqlHelper.EscapeString(LogContent + $". At {Path.GetFileName(sourceFilePath)}. line: {sourceLineNumber}"),
            UserID = "",
            ObjectGuid = Guid.NewGuid().ToString()
        };
        CacheObject.lstLogActivity.Enqueue(log);
    }
    public static void AddActivityLog(string LogContent, object obj, string Ip = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        if (LogContent.Length > 10000) LogContent = LogContent.Substring(0, 9000);
        LogActivity log = new LogActivity()
        {
            CreateDate = DateTime.Now,
            IP = Ip,
            LogContent = MySqlHelper.EscapeString(LogContent + $". At {Path.GetFileName(sourceFilePath)}. line: {sourceLineNumber}"),
            UserID = "",
            ObjectGuid = Guid.NewGuid().ToString(),
            InOutput = JsonConvert.SerializeObject(obj)
        };
        CacheObject.lstLogActivity.Enqueue(log);
    }
    public static void AddErrorLog(string LogContent, [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0, string ProcessContent = "", string Ip = "")
    {
        if (LogContent.Length > 10000) LogContent = LogContent.Substring(0, 9000);
        LogError log = new LogError()
        {
            CreateDate = DateTime.Now,
            LogContent = MySqlHelper.EscapeString(LogContent + $". At {Path.GetFileName(sourceFilePath)}. line: {sourceLineNumber}") ,
            StatusId = 0,
            ProcessContent = ProcessContent,
            TypeLog = 0,
        };
        CacheObject.lstLogError.Enqueue(log);
    }

    public static object CombineObjects(this object item, object add)
    {
        if (item == null) return add;
        if (add == null) return item;
        var ret = new ExpandoObject() as IDictionary<string, object>;

        var props = item.GetType().GetProperties();
        foreach (var property in props)
        {

            if (property.CanRead)
            {
                ret[property.Name] = property.GetValue(item);
            }
        }

        props = add.GetType().GetProperties();
        foreach (var property in props)
        {
            if (property.CanRead)
            {
                ret[property.Name] = property.GetValue(add);
            }
        }

        return ret;
    }
    /// <summary>
    /// Xóa các Propertity có List`1 và string String[]
    /// </summary>
    /// <param name="item"></param>
    /// <param name="add"></param>
    /// <returns></returns>
    public static object CombineObjectsReplication(this object item, object add)
    {
        var ret = new ExpandoObject() as IDictionary<string, object>;

        var props = item.GetType().GetProperties();
        foreach (var property in props)
        {
            if ("List`1" == property.PropertyType.Name) continue;
            if ("String[]" == property.PropertyType.Name) continue;
            if (property.CanRead)
            {
                ret[property.Name] = property.GetValue(item);
            }
        }

        props = add.GetType().GetProperties();
        foreach (var property in props)
        {
            if (property.CanRead)
            {
                ret[property.Name] = property.GetValue(add);
            }
        }

        return ret;
    }
    public static void ForEach_<T>(this IEnumerable<T> data, Action<T> action)
    {
        if (data != null)
        {
            if (data.Count() != 0)
            {
                foreach (var item in data)
                {
                    action(item);
                }
            }
        }
    }
    public static void AddRange<T, S>(this Dictionary<T, S> source, Dictionary<T, S> collection)
    {
        if (collection == null)
        {
            throw new ArgumentNullException("Collection is null");
        }

        foreach (var item in collection)
        {
            if (!source.ContainsKey(item.Key))
            {
                source.Add(item.Key, item.Value);
            }
            else
            {
                // handle duplicate key issue here
            }
        }
    }

    public static string MultiThreadDatatabase(Dictionary<string, Dictionary<string, object>> dic, DBM dbm)
    {
        try
        {
            foreach (var item in dic)
            {
                if (item.Value == null) return "Dữ liệu rỗng";
                if (item.Key == "BulkCopyDynamic" || item.Key == "BulkMergeDynamic")
                {
                    foreach (var item_ in item.Value)
                    {
                        var result = ((IEnumerable)item_.Value).Cast<object>().Select(item =>
                        {
                            if (item is ExpandoObject)
                            {
                                return (ExpandoObject)item;
                            }
                            else
                            {
                                // Chuyển đổi đối tượng vô danh hoặc kiểu khác thành ExpandoObject
                                IDictionary<string, object> expando = new ExpandoObject();
                                foreach (var property in item.GetType().GetProperties())
                                {
                                    expando[property.Name] = property.GetValue(item);
                                }
                                return (ExpandoObject)expando;
                            }
                        }).ToList();
                        string msg = DBM.ZBulkMerge(dbm, result.ToDataTable(), item_.Key);
                        if (msg.Length > 0) return msg;
                    }
                    continue;
                }
                if (item.Key == "BulkCopy" || item.Key == "BulkMerge")
                {
                    foreach (var item_ in item.Value)
                    {
                        var result = ((IEnumerable)item_.Value).Cast<object>().ToList();
                        string msg = DBM.ZBulkMerge(dbm, result.ToDataTable(), item_.Key);
                        if (msg.Length > 0) return msg;
                    }
                    continue;
                }
                if (item.Key == "BulkDelete")
                {
                    foreach (var item_ in item.Value)
                    {
                        var result = ((IEnumerable)item_.Value).Cast<object>().ToList();
                        string msg = DBM.ZBulkDelete(dbm, result.ToDataTable(), item_.Key);
                        if (msg.Length > 0) return msg;
                    }
                }
            }
        }
        catch (Exception e)
        {
            return $"StackTrace: {e.StackTrace}, Message: {e.Message}";
        }
        return "";
    }
    private static DataTable ToDataTable<T>(this IList<T> list, DataTable dt = null)
    {
        string text = "";
        string GenericTypeArgumentsName = list.GetEnumerator().GetType().GenericTypeArguments[0].Name;
        if (GenericTypeArgumentsName == "ExpandoObject")
        {
            IList<ExpandoObject> ListExpandoObject = (IList<ExpandoObject>)list;
            text = ListObjectToDataTable(ListExpandoObject, out dt);
        }
        else if (GenericTypeArgumentsName == "Object")
        {
            IList<object> ListObject = (IList<object>)list;
            text = ListObjectToDataTable(ListObject, out dt);
        }
        else
        {
            text = Convertor.ListToDataTable(list, out dt);
        }
        if (text.Length > 0)
        {
            throw new Exception(text);
        }
        return dt;
    }
    private static string ListObjectToDataTable(this IList<object> ListObjects, out DataTable dt)
    {
        dt = new DataTable();
        object[] objects = ListObjects.ToArray();
        try
        {
            if (objects != null && objects.Length > 0)
            {
                Type t = objects[0].GetType();
                dt = new DataTable(t.Name);
                foreach (PropertyInfo pi in t.GetProperties())
                {
                    dt.Columns.Add(new DataColumn
                    {
                        AllowDBNull = true,
                        ColumnName = pi.Name,
                        DataType = pi.PropertyType.Name == "Nullable`1" ? pi.PropertyType.GenericTypeArguments[0] : pi.PropertyType
                    });
                }
                foreach (var o in objects)
                {
                    DataRow dr = dt.NewRow();
                    foreach (DataColumn dc in dt.Columns)
                    {
                        PropertyInfo property = o.GetType().GetProperty(dc.ColumnName);
                        dr[dc.ColumnName] = property.PropertyType.Name == "Nullable`1" ? DBNull.Value : property.GetValue(o, null);
                    }

                    dt.Rows.Add(dr);
                }

            }
        }
        catch (Exception ex)
        {
            return $"StackTrace: {ex.StackTrace}, Message: {ex.Message}";
        }
        return "";

    }
    private static Type ObjGetType<T>(this T obj)
    {
        var type = obj == null ? typeof(T) : obj.GetType();
        //type = typeof(T);

        return type;
    }
    private static string ListObjectToDataTable(this IList<ExpandoObject> list, out DataTable dt)
    {
        dt = new DataTable();
        try
        {
            if (list == null || list.Count == 0) return "ERROR: input null";
            IDictionary<string, object> propertyValues = list.FirstOrDefault();
            foreach (var property in propertyValues.Keys)
            {
                if (propertyValues[property] == null) continue;
                //var type = propertyValues[property].ObjGetType();
                dt.Columns.Add(new DataColumn
                {
                    AllowDBNull = true,
                    ColumnName = property,
                    DataType = propertyValues[property].GetType()
                    //DataType = type,
                    //DataType = propertyValues[property] == null? typeof(DBNull) : propertyValues[property].GetType()
                });
            }

            // Gán giá trị
            foreach (var item in list)
            {
                DataRow row = dt.NewRow();
                IDictionary<string, object> rowValues = item;
                foreach (var property in propertyValues.Keys)
                {
                    if (rowValues[property] == null) continue;
                    row[property] = rowValues[property];
                }
                dt.Rows.Add(row);
            }
        }
        catch (Exception ex)
        {
            return $"StackTrace: {ex.StackTrace}, Message: {ex.Message}";
        }
        return "";
    }
    public static Dictionary<string, object> OverwriteDataIntoModel(Dictionary<string, object> input, List<Dictionary<string, object>> resultData)
    {
        try
        {
            foreach (var item in input)
            {
                List<object> data = new List<object>();
                object DataToInsert = null;
                foreach (var row in resultData)
                {
                    DataToInsert = item.Key == row.FirstOrDefault().Value.ToString() ? item.Value : null;
                    if (DataToInsert == null) continue;
                    Type itemType = DataToInsert.GetType().GetGenericArguments()[0];
                    object newItem = Activator.CreateInstance(itemType);
                    foreach (var pair in row)
                    {
                        string columnName = pair.Key;
                        object columnValue = pair.Value;
                        if (columnValue != null && columnValue.GetType() != typeof(DBNull) && columnName != "KeyRowData")
                        {
                            PropertyInfo property = newItem.GetType().GetProperty(columnName);
                            if (property != null)
                            {
                                var DataType = property.PropertyType.Name == "Nullable`1" ?                 property.PropertyType.GenericTypeArguments[0]
                                : property.PropertyType;
                                object convertedValue = null;
                                if (DataType.IsEnum)
                                {
                                    convertedValue = Enum.ToObject(DataType, columnValue);
                                }
                                else if (DataType == typeof(string))
                                {
                                    convertedValue = columnValue.ToString();
                                }
                                else
                                {
                                    convertedValue = Convert.ChangeType(columnValue, DataType);
                                }
                                property.SetValue(newItem, convertedValue);
                            }
                        }
                    }
                    data.Add(newItem);
                }
                input[item.Key] = data;
            }
        }
        catch (Exception ex)
        {
            Log.ProcessAndToResultError($"Stacktrace: {ex.StackTrace}, Message: {ex.Message}");
        }
        return input;
    }
    public static List<Dictionary<string, object>> GetDataFromStoredProcedure(string connectionString, string storedProcedureName, Dictionary<string, string> Parameters)
    {
        List<Dictionary<string, object>> resultData = new List<Dictionary<string, object>>();
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(storedProcedureName, connection);
                command.CommandType = CommandType.StoredProcedure;
                foreach (var item in Parameters)
                {
                    command.Parameters.Add(new MySqlParameter(item.Key, item.Value));
                }
                int resultIndex = 0;
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    do
                    {
                        resultIndex++;
                        while (reader.Read())
                        {
                            Dictionary<string, object> rowData = new Dictionary<string, object>();
                            rowData.Add("KeyRowData", resultIndex);
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                string columnName = reader.GetName(i);
                                object columnValue = reader.GetValue(i);
                                rowData.Add(columnName, columnValue);
                            }
                            resultData.Add(rowData);
                        }
                    } while (reader.NextResult());

                }
            }
            catch (Exception ex)
            {
                Log.ProcessAndToResultError($"StackTrace: {ex.StackTrace}, Message: {ex.Message}.");
            }
        }

        return resultData;
    }
    public static string[] StringToArray(this string string_, string charSplit, string[] array = null)
    {
        if (string_.IsEmpty())
        {
            array = new string[0];
        }
        else
        {
            array = string_.Split(charSplit);
        }
        return array;

    }
    public static byte[] ReadAllBytes(this Stream inStream)
    {
        if (inStream is MemoryStream inMemoryStream)
            return inMemoryStream.ToArray();

        using (var outStream = new MemoryStream())
        {
            inStream.CopyTo(outStream);
            return outStream.ToArray();
        }
    }
    public static string ObjectToModel<T>(this object Object, out List<T> result)
    {
        result = null;
        string msg = Convertor.ObjectToJson(Object, out string jsonValue);
        if (msg.Length > 0) return msg;
        try
        {
            result = JsonConvert.DeserializeObject<List<T>>(jsonValue);
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
        return "";
    }
    public static MemoryStream StreamToMemory(this Stream str)
    {
        MemoryStream memory = new MemoryStream();
        str.CopyTo(memory);
        return memory;
    }

    public static T? JToObject<T>(this JObject obj)
    {
        JsonSerializer serializer = new JsonSerializer { NullValueHandling = NullValueHandling.Ignore };
        return (T)obj.ToObject(typeof(T), serializer);
    }

    /// Upload file seaweed sau khi FileComplete
    ///
    public async static void UploadFileOnComplete(FileCompleteContext context)
    {
        var Store = new TusDiskStore(StoreDisk);
        try
        {
            AddActivityLog($"Upload success fileID: {context.FileId}//");
            ITusFile file = await context.GetFileAsync();
            using System.IO.Stream stream = await file.GetContentAsync(context.CancellationToken);

            if (!stream.CanRead) throw new Exception("Lỗi khi đọc file");
            if (stream.Length == 0) { Ultils.AddErrorLog("Stream rỗng"); return; }
            int? NumberPage = null;
            string extension = GetExtensionByBytes(stream);
            AddActivityLog($"fileID: {context.FileId} GetExtensionByBytes: isseek: {stream.CanSeek}");
            stream.Position = 0;
            //if (extension.ObjToString().ToLower() == "pdf") NumberPage = PdfHandler.GetNumberPage(stream);
            //AddActivityLog($"fileID: {context.FileId} UploadFileOnComplete: extension: {extension} NumberPage: {NumberPage}. GetNumberPage isseek: {stream.CanSeek}");

            // Create url
            FileService fileService = new FileService();
            string msg = fileService.CreateSeaweedUrl(out Seaweed sea, 0, 1);
            if (msg.Length > 0) AddErrorLog(msg);
            string url = sea.publicUrl + "/" + sea.fid;
            if (!url.StartsWith("https")) url = "https://" + url;

            // UploadFileSeaWeed 
            fileService.UploadFileSeaWeedByStreamAsync(stream, $".{extension}", sea);

            Guid guid = Guid.NewGuid();
            CacheObject.lstFile.Add(context.FileId, new ObjectFile
            {
                ObjectFileID = context.FileId.ToGuid(guid).ObjToString(),
                FileUrl = url,
                //NumberPage = NumberPage,
            });
            AddActivityLog($"Upload Into Seaweed success: URL: {url}");

            Store.DeleteFileAsync(context.FileId, context.CancellationToken);
            var count = Store.RemoveExpiredFilesAsync(context.CancellationToken);
            AddActivityLog($"Delete success fileID: {context.FileId}// && RemoveExpiredFilesAsync : {count} files");
        }
        catch (Exception ex)
        {
            Store.DeleteFileAsync(context.FileId, context.CancellationToken);
            Ultils.AddErrorLog(ex.Message + ". Stacktrace: " + ex.StackTrace);
        }

    }

    public static string GetExtensionByBytes(Stream checkStream)
    {
        var Results = Inspector.Inspect(checkStream);
        return Results.ByFileExtension().First()?.Extension;
    }
    public static string GetExtensionByStream(MemoryStream checkStream)
    {
        var Results = Inspector.Inspect(checkStream);
        return Results.ByFileExtension().First().Extension;
    }
    public static T DeepCopy<T>(this T self)
    {
        var serialized = JsonConvert.SerializeObject(self);
        return JsonConvert.DeserializeObject<T>(serialized);
    }

    public static string Append(this string self, string append, string separator = "")
    {
        if (self.IsEmpty()) return append;
        return self  + separator + append;
    }
    public static string UploadFileSeaWeedByStream(Stream stream, out Seaweed sea, out string url, int Expritime = 0, int Count = 1)
    {
        sea = new Seaweed();
        url = "";
        try
        {
            string msg = ""; /* ValidateFile(file, 10);*/
            if (msg.Length > 0) return msg;

            // lấy url 
            // Lấy link để upload file từ seaweed
            msg = Ultility.NewSeaweedAssign(Constant.SEAWEED_SEVER, out sea, Constant.COLLECTION, Count, Expritime);
            if (msg.Length > 0) return msg;

            msg = Ultility.UploadFileSeaweed(stream, "", sea.url + "/" + sea.fid, out dynamic _);
            if (msg.Length > 0) return msg;

            url = sea.publicUrl + "/" + sea.fid;
            if (!url.StartsWith("https")) url = "https://" + url;
        }
        catch (Exception ex)
        {
            return ex.Message + ". Stacktrace: " + ex.StackTrace;
        }
        return "";
    }

    public static string GetOrganization(string Issuer)
    {
        if (Issuer.IsEmpty()) return "";
        return Issuer
        .Split(',')
        .Select(part => part.Trim())
        .FirstOrDefault(part => part.StartsWith("O="))
        ?.Substring(2); // Bỏ tiền tố như "O="
    }

    public static string CheckApproveSign(string UserID, string SerialNumber)
    {
        // Kiểm tra serial này đã đăng ký chưa.
        string msg = DBM.GetList("usp_RepresentCertificate_GetListToken", new { UserID, Status = 2 }, out List<Token_VM> lstToken);
        if (lstToken.IsEmpty()) return $"Bạn chưa đăng ký chữ ký số. Hãy đăng ký chữ ký số trước. {UserID}".ToMessageForUser();

        var certificates = lstToken.FirstOrDefault(r => r.SerialNumber.ObjToString().ToLower() == SerialNumber.ObjToString().ToLower());
        if (certificates == null) return $"Chữ ký số này chưa được đăng ký hoặc phê duyệt: {SerialNumber}".ToMessageForUser();
        if (certificates.ExpDate < DateTime.Now) return "Chữ ký số này đã hết hạn".ToMessageForUser();

        return "";
    }
}