using InternshipPortal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace InternshipPortal.Data
{
    public static class SampleDataSeeder
    {
        public static void SeedSampleData(ApplicationDbContext context)
        {
            // Check if data already exists
            if (context.Opportunities.Any())
            {
                return; // Data already seeded
            }

            // Create sample approved employers first
            var employer1 = new Employer
            {
                CompanyName = "Tech Solutions Inc.",
                Email = "contact@techsolutions.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Phone = "+92 300 1234567",
                About = "Leading technology company specializing in software development and IT solutions.",
                Address = "Karachi, Pakistan",
                IsApproved = true,
                CreatedDate = DateTime.Now.AddDays(-30)
            };

            var employer2 = new Employer
            {
                CompanyName = "Digital Marketing Hub",
                Email = "hr@digitalmarketing.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Phone = "+92 300 7654321",
                About = "Award-winning digital marketing agency helping businesses grow online.",
                Address = "Lahore, Pakistan",
                IsApproved = true,
                CreatedDate = DateTime.Now.AddDays(-25)
            };

            var employer3 = new Employer
            {
                CompanyName = "Creative Designs Studio",
                Email = "info@creativedesigns.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Phone = "+92 300 9876543",
                About = "Professional graphic design and branding studio with 10+ years of experience.",
                Address = "Islamabad, Pakistan",
                IsApproved = true,
                CreatedDate = DateTime.Now.AddDays(-20)
            };

            context.Employers.AddRange(employer1, employer2, employer3);
            context.SaveChanges();

            // Create sample opportunities
            var opportunities = new[]
            {
                new Opportunity
                {
                    EmployerId = employer1.EmployerId,
                    Title = "Web Developer Intern",
                    Description = "We are looking for a motivated web developer intern to join our team. You will work on real projects using React, Node.js, and MongoDB. This is a great opportunity to gain hands-on experience in full-stack development.",
                    Type = "Internship",
                    Nature = "Paid",
                    Mode = "Hybrid",
                    Stipend = 25000,
                    Duration = "3 months",
                    PostedDate = DateTime.Now.AddDays(-5),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer1.EmployerId,
                    Title = "Mobile App Development",
                    Description = "Seeking a skilled Flutter developer for a mobile app project. Must have experience with Firebase and REST APIs. Project duration is flexible.",
                    Type = "Freelancing",
                    Nature = "Paid",
                    Mode = "Online",
                    Stipend = 50000,
                    Duration = "2 months",
                    PostedDate = DateTime.Now.AddDays(-3),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer2.EmployerId,
                    Title = "Social Media Marketing Intern",
                    Description = "Join our dynamic marketing team as a social media intern. You'll create content, manage campaigns, and analyze performance metrics across multiple platforms.",
                    Type = "Internship",
                    Nature = "Paid",
                    Mode = "Online",
                    Stipend = 20000,
                    Duration = "6 months",
                    PostedDate = DateTime.Now.AddDays(-7),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer2.EmployerId,
                    Title = "Content Writing Project",
                    Description = "We need a talented content writer to create blog posts and articles for our clients. Must have excellent English writing skills and SEO knowledge.",
                    Type = "Freelancing",
                    Nature = "Paid",
                    Mode = "Online",
                    Stipend = 15000,
                    Duration = "1 month",
                    PostedDate = DateTime.Now.AddDays(-2),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer3.EmployerId,
                    Title = "Graphic Design Intern",
                    Description = "Looking for a creative graphic designer to assist with client projects. You'll work on logos, branding materials, and social media graphics using Adobe Creative Suite.",
                    Type = "Internship",
                    Nature = "Unpaid",
                    Mode = "Offline",
                    Stipend = 0,
                    Duration = "3 months",
                    PostedDate = DateTime.Now.AddDays(-10),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer3.EmployerId,
                    Title = "UI/UX Design for E-commerce App",
                    Description = "Need a UI/UX designer to create modern and user-friendly designs for our new e-commerce mobile application. Experience with Figma required.",
                    Type = "Freelancing",
                    Nature = "Paid",
                    Mode = "Online",
                    Stipend = 40000,
                    Duration = "1.5 months",
                    PostedDate = DateTime.Now.AddDays(-1),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer1.EmployerId,
                    Title = "Data Science Intern",
                    Description = "Join our data team to work on machine learning projects. You'll analyze datasets, build predictive models, and create visualizations using Python and related libraries.",
                    Type = "Internship",
                    Nature = "Paid",
                    Mode = "Hybrid",
                    Stipend = 30000,
                    Duration = "4 months",
                    PostedDate = DateTime.Now.AddDays(-8),
                    IsActive = true
                },
                new Opportunity
                {
                    EmployerId = employer2.EmployerId,
                    Title = "SEO Optimization Project",
                    Description = "Looking for an SEO expert to optimize our clients' websites. Tasks include keyword research, on-page optimization, and link building strategies.",
                    Type = "Freelancing",
                    Nature = "Paid",
                    Mode = "Online",
                    Stipend = 35000,
                    Duration = "2 months",
                    PostedDate = DateTime.Now.AddDays(-4),
                    IsActive = true
                }
            };

            context.Opportunities.AddRange(opportunities);
            context.SaveChanges();
        }
    }
}