using System;
using System.ComponentModel.DataAnnotations;

namespace HarcamaTakip.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık boş bırakılamaz.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalı.")]
        public decimal Amount { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateTime Date{ get; set; }

        public string? Category { get; set; }
    }
}