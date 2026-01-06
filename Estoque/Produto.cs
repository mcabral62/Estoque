using System.Globalization;
namespace Estoque
{
    internal class Produto
    {
        public int Codigo { get; private set; }
        public string Nome { get; set; }
        public double Preco { get; set; }
        public double Quantidade { get; private set; }

        public Produto(int codigo, string nome, double preco)
        {
            Codigo = codigo;
            Nome = nome;
            Preco = preco;
        }

        public Produto(int codigo, string nome, double preco, double quantidade) : this(codigo, nome, preco)
        {
            Quantidade = quantidade;
        }

        public double CalculoDeValor()
        {
            double Total = Preco * Quantidade;
            return Total;
        }

        public void AdicionarProduto(double quantidade)
        {
            Quantidade += quantidade;
        }
        public void RemoverProduto(double quantidade)
        {
            if (quantidade <= Quantidade)
            {
                {
                    Quantidade -= quantidade;
                }
            }
            else
            {
                Console.WriteLine("ERRO, saldo insulficiente para remover.");
            }
        }
        public override string ToString()
        {
            return "Equipamento: " + Nome + ", Código: " + Codigo + ", Estoque: " + Quantidade + " unidades, Valor Total: $ " + CalculoDeValor().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
