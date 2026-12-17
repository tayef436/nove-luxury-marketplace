using System;
using System.Windows.Forms;
using Nove.DataAccess;
using Nove.Helpers;

namespace Nove.Models
{
    public enum UserRole { SuperAdmin, Admin, Customer }

    /// <summary>
    /// ABSTRACTION + INHERITANCE: the common part of every account. SuperAdmin, BrandOwner and Customer extend it.
    /// ENCAPSULATION: fields are private, properties validate before they accept a value.
    /// </summary>
    public abstract class User
    {
        private string _fullName;
        private string _email;
        private string _phone;
        private string _address;

        public int UserId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!Validator.HasText(value, 100)) throw new NoveException("Full name is required (max 100 characters).");
                _fullName = value.Trim();
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (!Validator.IsEmail(value)) throw new NoveException("Enter a valid email address.");
                _email = value.Trim().ToLowerInvariant();
            }
        }

        public string Phone
        {
            get { return _phone; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !Validator.IsPhone(value))
                    throw new NoveException("Enter a valid Bangladeshi mobile number (e.g. 01711223344).");
                _phone = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        public string Address
        {
            get { return _address; }
            set
            {
                if (value != null && value.Trim().Length > 200) throw new NoveException("Address is too long (max 200 characters).");
                _address = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        /// <summary>Used by the repository for rows that already live in the database (trusted data, no re-validation).</summary>
        internal void LoadPersisted(string fullName, string email, string phone, string address)
        {
            _fullName = fullName; _email = email; _phone = phone; _address = address;
        }

        public bool IsActive { get { return Status == "Active"; } }

        /// <summary>Which kind of account this is (each subclass answers for itself).</summary>
        public abstract UserRole Role { get; }

        /// <summary>Text of the coloured badge in the page header.</summary>
        public abstract string RoleLabel { get; }

        /// <summary>POLYMORPHISM: every role opens its own window. The login screen only calls CreateShell().</summary>
        public abstract Form CreateShell();

        public virtual string Greeting() { return "Welcome, " + FullName; }
    }
}
