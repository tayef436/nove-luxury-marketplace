using System;
using System.Collections.Generic;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Interfaces;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Services
{
    public class AuthService
    {
        private const int MaxAttempts = 3;
        private static readonly TimeSpan LockTime = TimeSpan.FromSeconds(30);
        // client-side lock-out only (no database change): email -> attempts / locked-until
        private static readonly Dictionary<string, int> Attempts = new Dictionary<string, int>();
        private static readonly Dictionary<string, DateTime> LockedUntil = new Dictionary<string, DateTime>();

        private readonly UserRepository _users = new UserRepository();
        private readonly IPasswordHasher _hasher;

        public AuthService() : this(new Sha256PasswordHasher()) { }
        public AuthService(IPasswordHasher hasher) { _hasher = hasher; }

        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
                throw new NoveException("Enter your email and password.");
            string key = email.Trim().ToLowerInvariant();

            DateTime until;
            if (LockedUntil.TryGetValue(key, out until))
            {
                if (DateTime.Now < until)
                    throw new NoveException("Too many wrong attempts. Try again in " + Math.Ceiling((until - DateTime.Now).TotalSeconds) + " seconds.");
                LockedUntil.Remove(key); Attempts.Remove(key);
            }

            User u = _users.FindByCredentials(key, _hasher.Hash(password));
            if (u == null)
            {
                int n; Attempts.TryGetValue(key, out n); n++;
                if (n >= MaxAttempts)
                {
                    LockedUntil[key] = DateTime.Now.Add(LockTime); Attempts.Remove(key);
                    throw new NoveException("Too many wrong attempts. Login is locked for " + (int)LockTime.TotalSeconds + " seconds.");
                }
                Attempts[key] = n;
                throw new NoveException("Invalid User ID or Password. Please try again (" + (MaxAttempts - n) + (MaxAttempts - n == 1 ? " attempt" : " attempts") + " left).");
            }

            Attempts.Remove(key);
            if (!u.IsActive) throw new NoveException("This account has been deactivated. Please contact the platform owner.");

            var brand = u as BrandOwner;
            if (brand != null)
            {
                if (brand.ShopStatus == "Pending") throw new NoveException("Your brand is still waiting for approval by the Super Admin.");
                if (brand.ShopStatus == "Rejected") throw new NoveException("Your brand registration was rejected. Please contact the platform owner.");
                if (brand.ShopStatus == "Suspended") throw new NoveException("Your brand has been suspended. Please contact the platform owner.");
            }
            return u;
        }

        public void RegisterCustomer(string name, string email, string phone, string address, string password, string confirm)
        {
            ValidateCommon(name, email, phone, address, password, confirm);
            if (string.IsNullOrWhiteSpace(address)) throw new NoveException("Delivery address is required.");
            _users.CreateCustomer(name.Trim(), email.Trim().ToLowerInvariant(), _hasher.Hash(password), phone.Trim(), address.Trim());
        }

        /// <summary>Brand owners register as "Admin"; the brand starts as Pending until the Super Admin approves it.</summary>
        public void RegisterBrand(string name, string email, string phone, string address, string password, string confirm, string brandName)
        {
            ValidateCommon(name, email, phone, address, password, confirm);
            if (!Validator.HasText(brandName, 100)) throw new NoveException("Brand name is required (max 100 characters).");
            if (_users.ShopNameExists(brandName.Trim())) throw new NoveException("A brand with this name already exists.");
            _users.CreateBrandOwner(name.Trim(), email.Trim().ToLowerInvariant(), _hasher.Hash(password), phone.Trim(), address, brandName.Trim(), address);
        }

        private void ValidateCommon(string name, string email, string phone, string address, string password, string confirm)
        {
            if (!Validator.HasText(name, 100)) throw new NoveException("Full name is required.");
            if (!Validator.IsEmail(email)) throw new NoveException("Enter a valid email address.");
            if (!Validator.IsPhone(phone)) throw new NoveException("Enter a valid Bangladeshi mobile number (e.g. 01711223344).");
            if (address != null && address.Length > 200) throw new NoveException("Address is too long (max 200 characters).");
            if (!Validator.IsPassword(password)) throw new NoveException("Password must be at least 6 characters.");
            if (password != confirm) throw new NoveException("The two passwords do not match.");
            if (_users.EmailExists(email.Trim().ToLowerInvariant())) throw new NoveException("An account with this email already exists.");
        }

        public void ChangePassword(int userId, string current, string newPass, string confirm)
        {
            if (string.IsNullOrEmpty(current)) throw new NoveException("Enter your current password.");
            if (!Validator.IsPassword(newPass)) throw new NoveException("The new password must be at least 6 characters.");
            if (newPass != confirm) throw new NoveException("The two new passwords do not match.");
            if (newPass == current) throw new NoveException("The new password must be different from the current one.");
            if (!_users.ChangePassword(userId, _hasher.Hash(current), _hasher.Hash(newPass)))
                throw new NoveException("Current password is wrong.");
        }
    }
}
