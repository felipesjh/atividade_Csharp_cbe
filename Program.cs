using System;

namespace Atividade
{

    class Program
    {

        static void Main(string[] args)
        {

            Console.WriteLine("Informar Nome");
            string nome = Console.ReadLine();
            Console.WriteLine("Informar Endereço");
            string endereco = Console.ReadLine();
            Console.WriteLine("Pessoa Física(f) ou Jurídica(j)");
            string tipoCliente = Console.ReadLine();

            if( tipoCliente == "f")
            {

                PessoaFisica pf = new PessoaFisica();
                pf.Nome = nome;
                pf.Endereco = endereco;

                Console.WriteLine("Informar CPF");
                pf.Cpf = Console.ReadLine();
                Console.WriteLine("Informar RG");
                pf.Rg = Console.ReadLine();

                Console.WriteLine("Informar o Valor da Compra");
                pf.Valor = float.Parse(Console.ReadLine());

                pf.PagarImposto(pf.Valor);


                Console.WriteLine("Exibindo todos os dados");
                Console.WriteLine("Nome : " + pf.Nome);
                Console.WriteLine("Endereço : " + pf.Endereco);
                Console.WriteLine("CPF : " + pf.Cpf);
                Console.WriteLine("RG : " + pf.Rg);
                Console.WriteLine("Valor da Comprar : " + pf.Valor.ToString("C"));
                Console.WriteLine("Valor Imposto : " + pf.ValorImposto.ToString("C"));
                Console.WriteLine("Valor Total : " + pf.Total.ToString("C"));


            }else if( tipoCliente == "j")
            {
                
                PessoaJuridica pj = new PessoaJuridica();
                pj.Nome = nome;
                pj.Endereco = endereco;

                Console.WriteLine("Informar CNPJ");
                pj.Cnpj = Console.ReadLine();
                Console.WriteLine("Informar IE");
                pj.Ie = Console.ReadLine();

                Console.WriteLine("Informar o Valor da Compra");
                pj.Valor = float.Parse(Console.ReadLine());

                pj.PagarImposto(pj.Valor);


                Console.WriteLine("Exibindo todos os dados");
                Console.WriteLine("Nome : " + pj.Nome);
                Console.WriteLine("Endereço : " + pj.Endereco);
                Console.WriteLine("CNPJ : " + pj.Cnpj);
                Console.WriteLine("IE : " + pj.Ie);
                Console.WriteLine("Valor da Comprar : " + pj.Valor.ToString("C"));
                Console.WriteLine("Valor Imposto : " + pj.ValorImposto.ToString("C"));
                Console.WriteLine("Valor Total : " + pj.Total.ToString("C"));

            }else{
                Console.WriteLine("Voce informou o valor errado entre 'f' ou 'j'");
            }


        }

    }

}