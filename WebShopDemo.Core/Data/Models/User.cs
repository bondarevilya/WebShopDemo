using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace WebShopDemo.Core.Data.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public int? UserCreatedId { get; set; }

        public int? UserUpdatedId { get; set; }

        [ForeignKey(nameof(UserCreatedId))]
        public User? UserCreated { get; set; }

        [ForeignKey(nameof(UserUpdatedId))]
        public User? UserUpdated { get; set; }
    }
}

