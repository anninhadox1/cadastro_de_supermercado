using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace supermercado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;


            while (opcao != 5)  // !=  diferente
            {

                Console.Clear();

                Console.WriteLine(@"
               
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀ █░█ █▀█ █▀▀ █▀█ █▀▄▀█ █▀▀ █▀█ █▀▀ ▄▀█ █▀▄ █▀█
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   ▄█ █▄█ █▀▀ ██▄ █▀▄ █░▀░█ ██▄ █▀▄ █▄▄ █▀█ █▄▀ █▄█");


                Console.ResetColor();
            Console.WriteLine("\n seja bem vindo no nosso supermercado !\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n 1 -  mercadoria");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n 2 - cliente");

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("\n 3- funcionario");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\n 4-fornecedor");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\n 5- sair");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n digite a opcao escolhida");
            Console.ResetColor();
            opcao = int.Parse(Console.ReadLine());


            switch (opcao)
            {
                case 1:
                    cadastroProduto();
                    break;

                case 2:
                        cadastroClientes();
                    break;

                case 3:

                    break;
                case 4:

                    break;
                case 5:
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("bye bye!!!");
                    Thread.Sleep(2009);
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("opcao invalida!!!");
                    Console.ResetColor();
                    Thread.Sleep(2000);
                    break;


            }

        }
    }
    static void cadastroProduto()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀█ █▀█ █▀█ █▀▄ █░█ ▀█▀ █▀█ █▀
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █▀▀ █▀▄ █▄█ █▄▀ █▄█ ░█░ █▄█ ▄█");

            
            Console.WriteLine("\n digite o nome do produto: ");
            string nomeProduto = Console.ReadLine();

            Console.WriteLine(",\n digite o preco do produto: ");
                double precoProduto = double.Parse(Console.ReadLine());

            Console.WriteLine("\n digite a marca do produto: ");
            string marcaproduto = Console.ReadLine();

            Console.WriteLine("\n digite a categoria do produto: ");
            string categoriaProduto = Console.ReadLine();

            Console.WriteLine("\n produto cadastrado com sucesso!! ");

            Thread.Sleep(2000);



        }


        static void cadastroClientes()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░█████╗░██╗░░░░░██╗███████╗███╗░░██╗████████╗███████╗░██████╗
██╔══██╗██║░░░░░██║██╔════╝████╗░██║╚══██╔══╝██╔════╝██╔════╝
██║░░╚═╝██║░░░░░██║█████╗░░██╔██╗██║░░░██║░░░█████╗░░╚█████╗░
██║░░██╗██║░░░░░██║██╔══╝░░██║╚████║░░░██║░░░██╔══╝░░░╚═══██╗
╚█████╔╝███████╗██║███████╗██║░╚███║░░░██║░░░███████╗██████╔╝
░╚════╝░╚══════╝╚═╝╚══════╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝╚═════╝░");

            Console.WriteLine("\n digite o nome do cliente: ");
            string nomeCliente = Console.ReadLine();

            Console.WriteLine(",\n digite o telefone do cliente: ");
            double telefoneCliente = double.Parse(Console.ReadLine());


            Console.WriteLine("\n digite o endereco: ");
            string enderecoCliente = Console.ReadLine();

            Console.WriteLine("\n digite o cpf do cliente: ");
            string cpfcliente = Console.ReadLine();

            Console.WriteLine("\n cliente cadastrado com sucesso!! ");

            Thread.Sleep(2000);



        }
        static void cadastrofuncionario()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

███████╗██╗░░░██╗███╗░░██╗░█████╗░██╗░█████╗░███╗░░██╗░█████╗░██████╗░██╗░█████╗░░██████╗
██╔════╝██║░░░██║████╗░██║██╔══██╗██║██╔══██╗████╗░██║██╔══██╗██╔══██╗██║██╔══██╗██╔════╝
█████╗░░██║░░░██║██╔██╗██║██║░░╚═╝██║██║░░██║██╔██╗██║███████║██████╔╝██║██║░░██║╚█████╗░
██╔══╝░░██║░░░██║██║╚████║██║░░██╗██║██║░░██║██║╚████║██╔══██║██╔══██╗██║██║░░██║░╚═══██╗
██║░░░░░╚██████╔╝██║░╚███║╚█████╔╝██║╚█████╔╝██║░╚███║██║░░██║██║░░██║██║╚█████╔╝██████╔╝
╚═╝░░░░░░╚═════╝░╚═╝░░╚══╝░╚════╝░╚═╝░╚════╝░╚═╝░░╚══╝╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░╚════╝░╚═════╝░");
            Console.WriteLine("\n digite o nome do funcionario: ");
            string nomeCliente = Console.ReadLine();

            Console.WriteLine(",\n digite o telefone do funcionario: ");
            double telefonefuncionario = double.Parse(Console.ReadLine());


            Console.WriteLine("\n digite o endereco do funcionario: ");
            string enderecofuncionario = Console.ReadLine();

            Console.WriteLine("\n digite o cpf do funcionario: ");
            string cpffuncionario = Console.ReadLine();

            Console.WriteLine("\n cliente cadastrado com sucesso!! ");

            Thread.Sleep(2000);



        }
        static void cadastro_do_fornecedor()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"


█▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀▀ █▀█ █▀█ █▄░█ █▀▀ █▀▀ █▀▀ █▀▄ █▀█ █▀█
█▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █▀░ █▄█ █▀▄ █░▀█ ██▄ █▄▄ ██▄ █▄▀ █▄█ █▀▄");
            Console.WriteLine("\n digite o nome do fornecedor: ");
            string nomefornecedor = Console.ReadLine();

            Console.WriteLine(",\n digite o telefone do fornecedor: ");
            double telefonefornecedor = double.Parse(Console.ReadLine());


            Console.WriteLine("\n digite o endereco do fornecedor: ");
            string enderecofornecedor = Console.ReadLine();

            Console.WriteLine("\n digite o cpf do fornecedor: ");
            string cpffornecedor = Console.ReadLine();

            Console.WriteLine("\n fornecedor cadastrado com sucesso!! ");

            Thread.Sleep(2000);





        }
        


        }



    }

    

