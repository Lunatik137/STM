using Newtonsoft.Json;
using System.Collections.Generic;

namespace STM.ViewModels.Authentication
{
    // -------------- Google
    public class UserProfileGoogle
    {
        [JsonProperty("id")]
        public string ExternalLoginID { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("given_name")]
        public string GivenName { get; set; }

        [JsonProperty("family_name")]
        public string FamilyName { get; set; }

        [JsonProperty("picture")]
        public string Avatar { get; set; }
    }

    // --------------- Facebook
    public class DataFaceBook
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    public class PictureFaceBook
    {
        [JsonProperty("data")]
        public DataFaceBook Data { get; set; }
    }

    public class UserProfileFacebook
    {
        [JsonProperty("id")]
        public string ID { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("picture")]
        public PictureFaceBook Picture { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("birthday")]
        public string Birthday { get; set; }
    }

    public class EmailAddress
    {
        [JsonProperty("elements")]
        public Elements_[] elements { get; set; }
    }
    public class Elements_
    {
        [JsonProperty("handle~")]
        public Handle Handle_ { get; set; }
        [JsonProperty("handle")]
        public string Handle { get; set; }
    }
    public class Handle
    {
        [JsonProperty("emailAddress")]
        public string emailAddress { get; set; }
    }

    public class UserProfileLinkekin
    {
        [JsonProperty("firstName")]
        public Name FirstName { get; set; }
        [JsonProperty("lastName")]
        public Name LastName { get; set; }

        [JsonProperty("profilePicture")]
        public ProfilePicture ProfilePicture { get; set; }

        [JsonProperty("id")]
        public string ID { get; set; }

        //[JsonProperty("gender")]
        //public string Gender { get; set; }

        //[JsonProperty("birthday")]
        //public string Birthday { get; set; }
    }
    public class ProfilePicture
    {
        [JsonProperty("displayImage~")]
        public DisplayImage displayImage { get; set; }
        [JsonProperty("displayImage")]
        public string displayImage_ { get; set; }
    }
    public class DisplayImage
    {
        [JsonProperty("paging")]
        public PagingLinkedin pagingLinkedin { get; set; }
        [JsonProperty("elements")]
        public Elements[] Elements { get; set; }
    }
    public class PagingLinkedin
    {
        public int count { get; set; }
        public int start { get; set; }
        public List<string> links { get; set; }
    }
    public class Elements
    {
        [JsonProperty("identifiers")]
        public Identifiers[] Identifiers { get; set; }
    }
    public class Identifiers
    {
        [JsonProperty("identifier")]
        public string Img { get; set; }
    }
    public class Name
    {
        public en_US_tName localized { get; set; }
        public PreferredLocale_Name preferredLocale { get; set; }
    }
    public class en_US_tName
    {
        public string en_US { get; set; }
    }
    public class PreferredLocale_Name
    {
        public string country { get; set; }
        public string language { get; set; }
    }
}
