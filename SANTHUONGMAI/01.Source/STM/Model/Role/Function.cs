public class Function
{
    public long FunctionID { get; set; }
    public long CategoryID { get; set; }
    public string ApiUrl { get; set; }
    public string Description { get; set; }
    public string ButtonShow { get; set; }
    public int Order { get; set; }
    //[JsonIgnore]
    public bool IsDelete { get; set; }
}
