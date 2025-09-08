using System;

namespace STM.Model
{
    public class ContactModel
    {
        public Guid ContactID { get; set; }
        public string FullName { get; set; }
        public string TopicMain { get; set; }
        public string TopicDetail { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string TopicNeeddSupport { get; set; }
        public string Content { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid CreateUser { get; set; }
        public Guid FileID { get; set; }
    }
}
