using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class User
    {
        public int Id{get; set;}
        public string Username{get; private set;}
        public string Email{get; private set;}
        public string PasswordHash {get; private set;}
        public string PhoneNumber {get; private set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        
        public DateTime CreatedAt { get; set; }


        public User(string username, string email, string passwordHash, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.");
            }
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required.");
            }
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password is required.");
            }
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ArgumentException("Phone number is required.");
            }

            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            PhoneNumber = phoneNumber;


        }
    }


}