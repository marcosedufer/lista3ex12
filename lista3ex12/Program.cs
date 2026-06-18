using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace marcoslista3ex12
{
    internal class Program
    {

            static void Main(string[] args)
            {
                string resposta;

                do
                {
                    int n;

                    do
                    {
                        Console.Write("Digite a quantidade de valores (1 a 19): ");
                        n = Convert.ToInt32(Console.ReadLine());

                        if (n <= 0 || n >= 20)
                        {
                            Console.WriteLine("Erro! O valor deve ser positivo e menor que 20.");
                        }

                    } while (n <= 0 || n >= 20);

                    int valor;
                    int maior = 0, menor = 0;
                    int soma = 0;
                    int positivos = 0;
                    int negativos = 0;

                    for (int i = 1; i <= n; i++)
                    {
                        Console.Write($"Digite o {i}º valor: ");
                        valor = Convert.ToInt32(Console.ReadLine());

                        if (i == 1)
                        {
                            maior = valor;
                            menor = valor;
                        }

                        if (valor > maior)
                            maior = valor;

                        if (valor < menor)
                            menor = valor;

                        soma += valor;

                        if (valor > 0)
                            positivos++;

                        if (valor < 0)
                            negativos++;
                    }

                    double media = (double)soma / n;
                    double percPositivos = (double)positivos * 100 / n;
                    double percNegativos = (double)negativos * 100 / n;

                    Console.WriteLine("\nRESULTADOS");
                    Console.WriteLine("Maior valor: " + maior);
                    Console.WriteLine("Menor valor: " + menor);
                    Console.WriteLine("Soma dos valores: " + soma);
                    Console.WriteLine("Média aritmética: " + media);
                    Console.WriteLine("Porcentagem de positivos: " + percPositivos + "%");
                    Console.WriteLine("Porcentagem de negativos: " + percNegativos + "%");

                    do
                    {
                        Console.Write("\nDeseja executar novamente? (SIM/NAO): ");
                        resposta = Console.ReadLine().ToUpper();

                        if (resposta != "SIM" && resposta != "NAO")
                        {
                            Console.WriteLine("Resposta inválida! Digite apenas SIM ou NAO.");
                        }

                    } while (resposta != "SIM" && resposta != "NAO");

                } while (resposta == "SIM");

                Console.WriteLine("\nPrograma encerrado.");
                Console.ReadKey();
            }
        }
    }