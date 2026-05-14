using ts_aula;

Console.WriteLine("Entre com os dados do produto");
Console.WriteLine("Nome: ");

Produto produto = new Produto();
produto.Nome = Console.ReadLine();

Console.WriteLine("Preco: ");
produto.Preco = double.Parse(Console.ReadLine());

Console.WriteLine("Quantidade: ");
produto.Quantidade = int.Parse(Console.ReadLine());

Console.WriteLine(produto.ToString());

Console.Write("Digite o número total de produtos para adicionar no estoque ");
int qtd = int.Parse(Console.ReadLine());

produto.AdicionarProduto(qtd);

Console.WriteLine(produto.ToString());

Console.Write("Digite o número total de produtos para remover no estoque ");
qtd = int.Parse(Console.ReadLine());

produto.RemoverProduto(qtd);

Console.WriteLine(produto.ToString());



