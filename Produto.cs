using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ts_aula
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public double ValorTotalEstoque()
        {
            return Quantidade * Preco;
        }

        public void AdicionarProduto(int quantidade)
        {
            Quantidade += quantidade;
        }

        public void RemoverProduto(int quantidade)
        {
            Quantidade -= quantidade;
        }

        public override string ToString()
        {
            return $"O produto: {Nome}, com preço: {Preco}, Quantidade:{Quantidade} tem o valor de estoque de {ValorTotalEstoque()}";
        }
    }
}
