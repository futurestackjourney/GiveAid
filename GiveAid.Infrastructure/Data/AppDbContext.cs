using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        //for Donation 
        public DbSet<Donation> Donations { get; set; }
        public DbSet<DonationCause> DonationCauses { get; set; }

        //For NGOs
        public DbSet<Ngo> Ngos { get; set; }

        //For Partner Companies
        public DbSet<PartnerCompany> PartnerCompanies { get; set; }

        //for Program / Event
        public DbSet<ProgramEvent> ProgramEvents { get; set; }
        public DbSet<ProgramEventInterest> ProgramEventInterests { get; set; }


        //for Gallery
        public DbSet<GalleryItem> GalleryItems { get; set; }

        //for Query / contact
        public DbSet<Query> Queries { get; set; }

        //for support
        public DbSet<Supporter> Supporters { get; set; }

        //for about section
        public DbSet<AboutSection> AboutSections { get; set; }
        public DbSet<AboutSectionImage> AboutSectionImages { get; set; }

        //for payment transition
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        //RESET PASSWORD TOKEN
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        //Contact Us
        public DbSet<ContactMessage> ContactMessages { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            // Donation -> User
            builder.Entity<Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict); // prevent cascade delete

            // Donation -> DonationCause
            builder.Entity<Donation>()
                .HasOne(d => d.Cause)
                .WithMany(c => c.Donations)
                .HasForeignKey(d => d.CauseId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentTransaction -> Donation
            builder.Entity<PaymentTransaction>()
                .HasOne(pt => pt.Donation)
                .WithMany() // optional: no navigation back needed
                .HasForeignKey(pt => pt.DonationId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentTransaction -> User
            builder.Entity<PaymentTransaction>()
                .HasOne(pt => pt.User)
                .WithMany() // optional: no navigation back needed
                .HasForeignKey(pt => pt.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Query -> User
            builder.Entity<Query>()
                .HasOne(q => q.User)
                .WithMany() // no navigation collection needed
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            //// ill add fk later 
            //// Donation ↔ User
            //builder.Entity<Donation>()
            //    .HasOne(d => d.User)
            //    .WithMany(u => u.Donations)
            //    .HasForeignKey(d => d.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //// Donation ↔ DonationCause
            //builder.Entity<Donation>()
            //    .HasOne(d => d.Cause)
            //    .WithMany(c => c.Donations)
            //    .HasForeignKey(d => d.CauseId)
            //    .OnDelete(DeleteBehavior.Restrict);



            // Apply Soft Delete Filter for all Entities
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    builder.Entity(entityType.ClrType)
                        .HasQueryFilter(GetIsDeletedFilter(entityType.ClrType));
                }
            }
        }


        private static LambdaExpression GetIsDeletedFilter(Type type)
        {
            var param = Expression.Parameter(type, "e");
            var prop = Expression.Property(param, nameof(BaseEntity.IsDeleted));
            var condition = Expression.Equal(prop, Expression.Constant(false));
            return Expression.Lambda(condition, param);
        }

    }
}
