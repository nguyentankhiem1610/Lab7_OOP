using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;


namespace OOP7
{
    [Serializable]
    public class Contact : ISerializable
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Notes { get; set; }

        public Contact() { }

        public Contact(string name, string phoneNumber, string email, string notes)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Notes = notes;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Name", Name);
            info.AddValue("PhoneNumber", PhoneNumber);
            info.AddValue("Email", Email);
            info.AddValue("Notes", Notes);
        }

        protected Contact(SerializationInfo info, StreamingContext context)
        {
            Name = info.GetString("Name");
            PhoneNumber = info.GetString("PhoneNumber");
            Email = info.GetString("Email");
            Notes = info.GetString("Notes");
        }

        public override string ToString()
        {
            return $"Tên : {Name}, Số điện thoại: {PhoneNumber}, Email: {Email}, Notes: {Notes}";
        }
    }
}