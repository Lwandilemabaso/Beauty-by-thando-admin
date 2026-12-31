using System;
using System.ComponentModel.DataAnnotations;

namespace BeautyByThandoAdmin.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public string ClientName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string Service { get; set; } = string.Empty;

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string AppointmentTime { get; set; } = string.Empty;

        public decimal ServicePrice { get; set; }

        public decimal DepositAmount { get; set; }

        public bool DepositPaid { get; set; }

        public string Status { get; set; } = "Pending";

        public string? SpecialNotes { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public DateTime DepositDueDate { get; set; }
    }
}