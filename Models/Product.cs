using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Models
{
    public class Product
    {
        public int ID { get; set; }

        [Required]
        public string PName { get; set; }

        public string PModel { get; set; }

        public string PCode { get; set; }

        public int PQuntity { get; set; }

        public decimal PPrice { get; set; }
    }
}
