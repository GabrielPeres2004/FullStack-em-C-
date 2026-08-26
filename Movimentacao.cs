using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFullStackApp
{
    internal class Movimentacao
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public string TipoMovimentacao { get; set; }
        public int QtdMovimentacao { get; set; }
        public int ProdutosId { get; set; }

    }
}
