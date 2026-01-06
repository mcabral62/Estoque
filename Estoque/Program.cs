using System.Globalization;
namespace Estoque
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Produto produto;

            Console.Write("Entre com o código do equipamento: ");
            int cd = int.Parse(Console.ReadLine());
            Console.Write("Entre com o nome do equipamento: ");
            string nome = Console.ReadLine();
            Console.Write("Entre com o valor do equipamento: ");
            double valor = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Entre com a quantidade do equipamento: ");
            double qtd = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            produto = new Produto(cd, nome, valor, qtd);
            Console.Write("Dados digitados: ");
            Console.Write(produto);
            Console.WriteLine();
            Console.Write("Deseja adicionar algum equipamento ao sistema? (s/n) ");
            char resp = char.Parse(Console.ReadLine());


            if (resp == 's')
            {
                Console.Write("Digite a quantidade desejada: ");
                double addInicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                produto.AdicionarProduto(addInicial);
            }
            Console.Write("Dados atualizados: ");
            Console.WriteLine(produto);
            Console.WriteLine("Deseja remover algum produto do estoque? (s/n) ");
            resp = char.Parse(Console.ReadLine());
            if (resp == 's')
            {
                Console.Write("Digite a quantidade desejada a ser removida: ");
                double quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                produto.RemoverProduto(quantia);
                Console.Write("Dados atualizados: ");
                Console.Write(produto);
            }
            else
            {
                Console.Write(produto);
                Console.WriteLine();
                Console.Write("PROGRAMA ENCERRADO!");
            }
        }
    }
}
