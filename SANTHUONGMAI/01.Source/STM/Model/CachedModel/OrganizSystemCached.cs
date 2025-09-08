using System;
using System.Collections.Generic;

namespace STM.Model.CachedModel
{
    public class OrganizSystemDeptCached
    {
        public Guid DeptID { get; set; }
        public string DeptName { get; set; }
        public Guid ParentID { get; set; }
        public int Level { get; set; }
        public int SortOrder { get; set; }
    }
    public class OrganizSystemMemberCached
    {
        public Guid MemberID { get; set; }
        public Guid DeptID { get; set; }
        public string MemberName { get; set; }
        public string Position { get; set; }
        public string Title { get; set; }
        public string Avatar { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int? SortOrder { get; set; } = 0;
        public string Description { get; set; }
    }

    // ....
    public class OrganizSystemDeptGetListCached
    {
        public Guid DeptID { get; set; }
        public string DeptName { get; set; }
        public Guid MemberID { get; set; }
        public string MemberName { get; set; }
        public string Position { get; set; }
        public string Title { get; set; }
        public string Avatar { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int SortOrder { get; set; }
        public string Description { get; set; }
        public int Level { get; set; }
        public List<OrganizSystemDeptGetListCached> children { get; set; }
    }
}
