using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterializacaoPrematura
{
    [Table("tbl_pessoa")]
    public class Pessoa
    {
        [Key]
        public  int Codigo { get; set; }
        public string Nome { get; set; }
    }
}
