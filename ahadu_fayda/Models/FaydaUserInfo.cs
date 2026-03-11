using System.Buffers.Text;

namespace ahadu_fayda.Models
{
    public class FaydaUserInfo
    {
        public string Sub { get; set; }
        //public byte[] Picture { get; set; }
        public string Birthdate { get; set; }
        public Address Address { get; set; }
        public string Gender { get; set; }
        public string Name { get; set; }
        public string Phone_Number { get; set; }
        public string Email { get; set; }
        public string Picture { get; set; }

    }

    public class Address
    {
        public string zone { get; set; }
        public string woreda { get; set; }
        public string region { get; set; }

        
    }
}
