public class Role
{
    public long RoleID { get; set; }
    public string RoleName { get; set; }
    public string Description { get; set; }
    //[JsonIgnore]
    public bool IsDelete { get; set; }
    public string LastUpdate { get; set; }
    public string RoleType { get; set; }
    public int Type { get; set; }
}
