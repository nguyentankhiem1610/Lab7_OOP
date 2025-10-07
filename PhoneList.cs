using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace OOP7
{
    [Serializable]
    public class PhoneList : ISerializable
    {
        private LinkedList<Contact> contacts = new LinkedList<Contact>();
        public LinkedList<Contact> Contacts
        {
            get { return contacts; }
            set { contacts = value; }
        }
        public PhoneList() { }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Contacts", contacts);
        }
        public PhoneList(SerializationInfo info, StreamingContext context)
        {
            contacts = (LinkedList<Contact>)info.GetValue("Contacts", typeof(LinkedList<Contact>));
        }
        public void AddContact(Contact contact)
        {
            contacts.AddLast(contact);
        }
        public Contact Find(string name)
        {
            foreach (Contact c in contacts)
            {
                if (c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return c; 
                }
            }
            return null;
        }
        // Loại bỏ danh bạ có thông tin trùng lặp (theo số điện thoại)
        public void CheckDuplicate()
        {
            LinkedListNode<Contact> node1 = Contacts.First;
            while (node1 != null)
            {
                LinkedListNode<Contact> node2 = node1.Next;
                while (node2 != null)
                {
                    if (node1.Value.PhoneNumber == node2.Value.PhoneNumber)
                    {
                        LinkedListNode<Contact> toRemove = node2;
                        node2 = node2.Next;
                        Contacts.Remove(toRemove);
                    }
                    else
                    {
                        node2 = node2.Next;
                    }
                }
                node1 = node1.Next;
            }
        }
        public void DisplayAll()
        {
            foreach (Contact c in contacts)
            {
                Console.WriteLine(c.ToString());
            }
        }
        public void SaveToFile(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    DataContractSerializer serializer = new DataContractSerializer(typeof(LinkedList<Contact>));
                    serializer.WriteObject(fs, contacts);

                    //serializer.WriteObject(fs, new List<Contact>(contacts));
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
        }

        public void LoadFromFile(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    DataContractSerializer serializer = new DataContractSerializer(typeof(LinkedList<Contact>));
                    //PhoneList loadedList = (PhoneList)serializer.ReadObject(fs);
                    LinkedList<Contact> loadedContacts = (LinkedList<Contact>)serializer.ReadObject(fs);
                    if (loadedContacts != null)
                    {
                        contacts = loadedContacts;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cannot read file: " + ex.Message);
            }
        }
    }
}