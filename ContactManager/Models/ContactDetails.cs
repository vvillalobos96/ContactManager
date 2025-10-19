/*Virginia Villalobos
    COP4813.0M1
    ContactDetails.cs
    --This document defines the values for Contact Details & how it will interface with the data base
    --It seeds data (Jane Doe)
    --It sets up our classes- Contact & Category
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Models
{
    public class ContactDetails : DbContext
    {
        public ContactDetails(DbContextOptions<ContactDetails> options) : base(options) { }

        public DbSet<Contact> Contacts
        {
            get;
            set;
        }

        public DbSet<Category> Categories
        {
            get;
            set;
        }

        //Seeding data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Emergency" },
            new Category { CategoryId = 2, Name = "Family" },
            new Category { CategoryId = 3, Name = "Friend" },
            new Category { CategoryId = 4, Name = "Colleage" },
            new Category { CategoryId = 5, Name = "Other" }
            );


            modelBuilder.Entity<Contact>().HasData(
                new Contact
                {
                    ContactId = 1,
                    DateAdded = DateTime.Now,
                    FirstName = "Jane",
                    LastName = "Doe",
                    Phone = "1231112222",
                    Email = "janed@test.com",
                    CategoryId = 1
                });
        }

    }
}
